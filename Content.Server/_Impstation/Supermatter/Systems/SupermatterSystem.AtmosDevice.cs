using Content.Server.Atmos.Piping.Components;
using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.Supermatter;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Vision.Components;
using Content.Shared.Atmos;
using Content.Shared.Radiation.Components;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class SupermatterSystem
{
    private EntityQuery<RadiationSourceComponent> _radiationSourceQuery;
    private EntityQuery<PsychologicalSoothingReceiverComponent> _psychologicalSoothingReceiverQuery;

    private void InitializeAtmosDevice()
    {
        _radiationSourceQuery = GetEntityQuery<RadiationSourceComponent>();
        _psychologicalSoothingReceiverQuery = GetEntityQuery<PsychologicalSoothingReceiverComponent>();

        SubscribeLocalEvent<SupermatterComponent, AtmosDeviceUpdateEvent>(OnAtmosDeviceUpdate);
    }

    private void OnAtmosDeviceUpdate(Entity<SupermatterComponent> ent, ref AtmosDeviceUpdateEvent args)
    {
        if (!_stagedThresholdQuery.TryComp(ent, out var stagedThreshold))
            return;

        var mix = _atmosphere.GetContainingMixture(ent.Owner, excite: true);
        if (mix == null)
            ent.Comp.GasStorage = GasMixture.SpaceGas;
        else
            ent.Comp.GasStorage = mix.RemoveRatio(ent.Comp.GasEfficiency);

        // TODO actually have everything process by dt
        var newPower = ProcessNewPower((ent, ent.Comp, stagedThreshold));
        var powerDecay = GetPowerDecay(ent, newPower);
        var power = Math.Max(newPower - powerDecay, 0f);
        StagedThreshold.SetCurrentValue((ent, stagedThreshold), power, SupermatterConstants.PowerKey);

        if (!ent.Comp.HasBeenPowered && power > 0f)
            LogFirstPower(ent);
        if (ent.Comp.Status != SupermatterStatusType.Delaminating)
            ent.Comp.PreferredDelamination = GetPreferredDelamination(ent, power);

        ProcessRadiation(ent, newPower);
        ProcessWaste(ent, mix, newPower, args.dt);
        ProcessDamage((ent, ent.Comp, stagedThreshold), mix, power);
        UpdateSupermatterStatus((ent, ent.Comp, stagedThreshold));
    }

    private float ProcessNewPower(Entity<SupermatterComponent, StagedThresholdComponent> ent)
    {
        // TotalMoles actually does a horizontal add so we can just store that value instead of recalculating it 5+ times
        var absorbedMoles = ent.Comp1.GasStorage.TotalMoles;

        // No less then zero, and no greater then one, we use this to do explosions and heat to power transfer.
        var powerRatio = Math.Clamp(GetMixtureModifier(ent.Comp1.GasStorage, absorbedMoles, data => data.PowerMixRatio), 0.0f, 1.0f);

        // Miasma is really just microscopic particulate. It gets consumed like anything else that touches the crystal.
        ent.Comp1.MatterPower += GetMiasmaToMatterPower(ent.Comp1.GasStorage, GetGasRatio(ent.Comp1.GasStorage, absorbedMoles, Gas.Ammonia), powerRatio, absorbedMoles);

        var addedPower = GetAbsorbedMatterPower(ent) + GetHeatPower(ent, powerRatio);
        return addedPower + StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.PowerKey);
    }

    private static float GetMiasmaToMatterPower(GasMixture gasStorage, float ammoniaRatio, float powerRatio, float totalMoles)
    {
        if (ammoniaRatio <= 0f)
            return 0f;

        var ammoniaPartialPressure = gasStorage.Pressure * ammoniaRatio;

        var consumedMiasma = Math.Clamp((ammoniaPartialPressure - SupermatterConstants.AmmoniaConsumptionPressure) /
                                        (ammoniaPartialPressure + SupermatterConstants.AmmoniaPressureScaling) *
                                        (1 + powerRatio * SupermatterConstants.AmmoniaGasMixScaling),
            0f, 1f);

        consumedMiasma *= ammoniaRatio * totalMoles;

        if (consumedMiasma < Atmospherics.GasMinMoles)
            return 0f;

        gasStorage.AdjustMoles(Gas.Ammonia, -consumedMiasma);
        return consumedMiasma * SupermatterConstants.AmmoniaPowerGain;
    }

    private static float GetAbsorbedMatterPower(Entity<SupermatterComponent> ent)
    {
        if (ent.Comp.MatterPower <= 0f)
            return 0f;

        // We base our removed power off 1/10 the matter power.
        var removedMatter = Math.Max(ent.Comp.MatterPower / SupermatterConstants.MatterPowerConversion, 40);
        ent.Comp.MatterPower = Math.Max(ent.Comp.MatterPower - removedMatter, 0);

        return removedMatter;
    }

    private static float GetHeatPower(Entity<SupermatterComponent> ent, float powerRatio)
    {
        // Based on gas mix, makes the power more based on heat or less effected by heat
        var tempFactor = powerRatio > 0.8 ? 50f : 30f;

        // If there is more frezon and N2 than anything else, we receive no power increase from heat
        return ent.Comp.GasStorage.Temperature * tempFactor / Atmospherics.T0C * powerRatio;
    }

    private static float GetPowerDecay(Entity<SupermatterComponent> ent, float power)
    {
        // Ramps up or down in increments of 0.02 up to the Ratio of CO2
        // Given infinite time, powerloss_dynamic_scaling = co2comp
        // Some value from 0-1
        var absorbedMoles = ent.Comp.GasStorage.TotalMoles;
        var co2powerloss = Math.Clamp(GetGasRatio(ent.Comp.GasStorage, absorbedMoles, Gas.CarbonDioxide) - ent.Comp.PowerlossDynamicScaling, -0.02f, 0.02f);
        ent.Comp.PowerlossDynamicScaling = Math.Clamp(ent.Comp.PowerlossDynamicScaling + co2powerloss, 0f, 1f);

        var powerlossMoleScaling = absorbedMoles * (1f / 20f);

        // Ranges from 0~1(1 - (0~1 * (1 / 20)))
        // We take the mol count, and scale it to be our inhibitor
        ent.Comp.PowerlossInhibitor = Math.Clamp(1 - ent.Comp.PowerlossDynamicScaling * powerlossMoleScaling, 0f, 1f);
        var powerReduction = MathF.Pow(power / 500f, 3f);

        return Math.Clamp(powerReduction * ent.Comp.PowerlossInhibitor, 0f, power * 0.83f * ent.Comp.PowerlossInhibitor);
    }

    private void ProcessRadiation(Entity<SupermatterComponent> ent, float power)
    {
        if (!_radiationSourceQuery.TryComp(ent.Owner, out var rad))
            return;

        var transmissionBonus = GetTransmissionBonus(ent.Comp.GasStorage);
        rad.Intensity =
            ent.Comp.RadsBase +
            power * Math.Max(0, 1f + transmissionBonus / 10f) * 0.003f * ent.Comp.RadsModifier;

        rad.Slope = Math.Clamp(rad.Intensity / 15, 0.2f, 1f);
    }

    private static float GetTransmissionBonus(GasMixture gasStorage)
    {
        var absorbedMoles = gasStorage.TotalMoles;
        var waterVaporRatio = GetGasRatio(gasStorage, absorbedMoles, Gas.WaterVapor);
        var h2OBonus = 1 - waterVaporRatio * 0.25f;
        var transmissionBonus = GetMixtureModifier(gasStorage, absorbedMoles, data => data.TransmitModifier);
        transmissionBonus *= h2OBonus;

        return transmissionBonus;
    }

    private void ProcessWaste(Entity<SupermatterComponent> ent, GasMixture? mix, float power, float deltaTime)
    {
        if (mix == null)
            return;

        var gasReleased = ent.Comp.GasStorage.Clone();
        var wasteModifier = Math.Max(GetMixtureModifier(ent.Comp.GasStorage, ent.Comp.GasStorage.TotalMoles, data => data.WasteModifier), SupermatterConstants.GasWasteModifierMinimum);
        var maxWasteTemperature = 2500f * wasteModifier;

        // Psychological soothing can reduce the energy used for waste gasses and temperatures by up to 20%.
        var soothingFactor = 1f;
        if (_psychologicalSoothingReceiverQuery.TryComp(ent, out var psyReceiver))
            soothingFactor -= psyReceiver.SoothedCurrent * 0.2f;

        // This has to be differentiated with respect to time, since its going to be interacting with systems
        // that also differentiate. Basically, if we don't multiply by deltaTime, the supermatter will explode faster if your server's tickrate is higher.
        var energy = power * SupermatterConstants.ReactionPowerModifier * soothingFactor * deltaTime;

        if (gasReleased.Temperature < maxWasteTemperature)
        {
            // Keep in mind we are only adding this temperature to (efficiency)% of the one tile the rock is on.
            // An increase of 4°C at 25% efficiency here results in an increase of 1°C / (#tilesincore) overall.
            // Power * 0.55 * 1.5~23 / 5
            gasReleased.Temperature += energy * wasteModifier / SupermatterConstants.ThermalReleaseModifier;
            gasReleased.Temperature = Math.Min(gasReleased.Temperature, maxWasteTemperature);
        }

        gasReleased.AdjustMoles(
            Gas.Plasma,
            Math.Max(energy * wasteModifier / SupermatterConstants.PlasmaReleaseModifier, 0f));
        gasReleased.AdjustMoles(
            Gas.Oxygen,
            Math.Max((energy + gasReleased.Temperature * wasteModifier - Atmospherics.T0C) / SupermatterConstants.OxygenReleaseModifier, 0f));

        // Release the waste
        _atmosphere.Merge(mix, gasReleased);
    }

    private void ProcessDamage(Entity<SupermatterComponent, StagedThresholdComponent> ent, GasMixture? mix, float power)
    {
        var absorbedMoles = ent.Comp1.GasStorage.TotalMoles;
        ent.Comp1.DamageArchived = StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.DamageKey);

        // We're in space or there is no gas to process
        if (!Transform(ent).GridUid.HasValue || mix is null || absorbedMoles < Atmospherics.GasMinMoles)
        {
            var voidDamage = Math.Max(power / 1000 * ent.Comp1.DamageMultiplier, 0.1f);

            StagedThreshold.ChangeCurrentValue((ent, ent.Comp2), voidDamage, SupermatterConstants.DamageKey);
            return;
        }

        var totalDamage = 0f;

        // Power only starts affecting damage when above initial threshold
        var powerDamage = Math.Max(power - StagedThreshold.GetLowestThresholdValue((ent, ent.Comp2), SupermatterConstants.PowerKey), 0f) / 500f * ent.Comp1.DamageMultiplier;
        totalDamage += powerDamage;

        // Mol count only starts affecting damage when it is above 600
        var moleDamage = Math.Max(absorbedMoles - SupermatterConstants.MolePenaltyThreshold, 0f) / 50f * ent.Comp1.DamageMultiplier;
        totalDamage += moleDamage;

        // Temperature start to have a positive effect on damage after 350
        var tempThreshold = Atmospherics.T0C + SupermatterConstants.HeatPenaltyThreshold;
        var temperature = mix.Temperature;
        totalDamage += GetHeatDamage(ent, absorbedMoles, temperature, tempThreshold);

        // Heat healing
        totalDamage += GetHeatHealing(ent, absorbedMoles, temperature, tempThreshold);

        var damage = Math.Min(SupermatterConstants.MaximumDamagePerCycle * StagedThreshold.GetHighestThresholdValue((ent, ent.Comp2), SupermatterConstants.DamageKey), totalDamage);
        StagedThreshold.ChangeCurrentValue((ent, ent.Comp2), damage, SupermatterConstants.DamageKey);
    }

    private static float GetHeatDamage(Entity<SupermatterComponent> ent, float absorbedMoles, float temperature, float tempThreshold)
    {
        // More moles of gases are harder to heat than fewer, so let's scale heat damage around them
        var moleHeatPenaltyThreshold = Math.Max(absorbedMoles / SupermatterConstants.MoleHeatPenalty, 0.25f);

        // Affects the damage heat does to the crystal
        var heatResistance = Math.Max(GetMixtureModifier(ent.Comp.GasStorage, absorbedMoles, data => data.HeatResistance), 1);

        return Math.Max(Math.Clamp(absorbedMoles / 200f, .5f, 1f) * temperature - tempThreshold * heatResistance, 0f) * moleHeatPenaltyThreshold / 150f * ent.Comp.DamageMultiplier;
    }

    private float GetHeatHealing(Entity<SupermatterComponent> ent, float absorbedMoles, float temperature, float tempThreshold)
    {
        if (absorbedMoles >= SupermatterConstants.MolePenaltyThreshold)
            return 0f;

        // Only has a net positive effect when the temp is below 313.15, heals up to 2 damage.
        // Psychologists increase this temp min by up to 45 
        var soothingValue = 0f;
        if (_psychologicalSoothingReceiverQuery.TryComp(ent, out var psyReceiver))
            soothingValue = psyReceiver.SoothedCurrent;

        return Math.Min(temperature - (tempThreshold + 45f * soothingValue), 0f) / 150f;
    }

    private static float GetGasRatio(GasMixture gasStorage, float totalMoles, Gas gas)
    {
        if (totalMoles < Atmospherics.GasMinMoles)
            return 0f;

        return gasStorage.GetMoles(gas) / totalMoles;
    }

    private static float GetMixtureModifier(GasMixture gasStorage, float totalMoles, Func<SupermatterGasData, float> getModifier)
    {
        if (totalMoles < Atmospherics.GasMinMoles)
            return 0f;

        var modifier = 0f;
        foreach (var (gas, data) in SupermatterConstants.GasData)
            modifier += gasStorage.GetMoles(gas) / totalMoles * getModifier(data);

        return modifier;
    }
}

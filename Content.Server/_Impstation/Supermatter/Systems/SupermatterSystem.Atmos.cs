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

    private void InitializeAtmosTick()
    {
        _radiationSourceQuery = GetEntityQuery<RadiationSourceComponent>();
        _psychologicalSoothingReceiverQuery = GetEntityQuery<PsychologicalSoothingReceiverComponent>();
    }

    /// <summary>
    /// Handle power and radiation output depending on atmospheric things.
    /// </summary>
    private void ProcessAtmos(Entity<SupermatterComponent> ent, GasMixture? mix, float atmosDeviceTime)
    {
        if (mix is null)
        {
            ent.Comp.GasStorage = null;
            return;
        }

        ent.Comp.GasStorage = mix.RemoveRatio(ent.Comp.GasEfficiency);

        // TotalMoles actually does a horizontal add so we can just store that value instead of recalculating it 5+ times
        var absorbedMoles = ent.Comp.GasStorage.TotalMoles;

        if (absorbedMoles < Atmospherics.GasMinMoles)
            return;

        // No less then zero, and no greater then one, we use this to do explosions and heat to power transfer.
        var powerRatio = Math.Clamp(GetMixtureModifier(ent.Comp.GasStorage, absorbedMoles, data => data.PowerMixRatio), 0.0f, 1.0f);

        var ammoniaMoles = ent.Comp.GasStorage.GetMoles(Gas.Ammonia);
        if (ammoniaMoles >= Atmospherics.GasMinMoles)
        {
            // Miasma is really just microscopic particulate. It gets consumed like anything else that touches the crystal.
            var matterPower = ConvertMiasmaToMatterPower(ent.Comp.GasStorage, ammoniaMoles / absorbedMoles, powerRatio, absorbedMoles);
            ent.Comp.MatterPower += matterPower;
        }

        // Affects the damage heat does to the crystal
        var heatResistance = GetMixtureModifier(ent.Comp.GasStorage, absorbedMoles, data => data.HeatResistance);
        ent.Comp.DynamicHeatResistance = Math.Max(heatResistance, 1);

        // More moles of gases are harder to heat than fewer, so let's scale heat damage around them
        ent.Comp.MoleHeatPenaltyThreshold = (float)Math.Max(absorbedMoles / SupermatterConstants.MoleHeatPenalty, 0.25);

        // Ramps up or down in increments of 0.02 up to the proportion of CO2
        // Given infinite time, powerloss_dynamic_scaling = co2comp
        // Some value from 0-1
        var co2powerloss = Math.Clamp(ent.Comp.GasStorage.GetMoles(Gas.CarbonDioxide) / absorbedMoles - ent.Comp.PowerlossDynamicScaling, -0.02f, 0.02f);
        ent.Comp.PowerlossDynamicScaling = Math.Clamp(ent.Comp.PowerlossDynamicScaling + co2powerloss, 0f, 1f);

        var powerlossMoleScaling = ent.Comp.GasStorage.TotalMoles * (1f / 20f);

        // Ranges from 0~1(1 - (0~1 * (1 / 20)))
        // We take the mol count, and scale it to be our inhibitor
        ent.Comp.PowerlossInhibitor =
            Math.Clamp(1 - ent.Comp.PowerlossDynamicScaling * powerlossMoleScaling, 0f, 1f);

        if (ent.Comp.MatterPower != 0)
        {
            // We base our removed power off 1/10 the matter_power.
            var removedMatter = Math.Max(ent.Comp.MatterPower / SupermatterConstants.MatterPowerConversion, 40);
            // Adds at least 40 power
            ent.Comp.Power += removedMatter;
            // Removes at least 40 matter power
            ent.Comp.MatterPower = Math.Max(ent.Comp.MatterPower - removedMatter, 0);
        }

        // Based on gas mix, makes the power more based on heat or less effected by heat
        var tempFactor = powerRatio > 0.8 ? 50f : 30f;

        // If there is more frezon and N2 than anything else, we receive no power increase from heat
        ent.Comp.Power += ent.Comp.GasStorage.Temperature * tempFactor / Atmospherics.T0C * powerRatio;

        ProcessRadiation(ent, GetMixtureModifier(ent.Comp.GasStorage, absorbedMoles, data => data.TransmitModifier), ent.Comp.GasStorage.GetMoles(Gas.WaterVapor) / absorbedMoles);

        // Affects plasma, o2 and heat output.
        ent.Comp.GasWasteModifier = GetMixtureModifier(ent.Comp.GasStorage, absorbedMoles, data => data.WasteModifier);

        ProcessWaste(ent.Owner, ent.Comp, atmosDeviceTime, mix);

        var powerReduction = (float)Math.Pow(ent.Comp.Power / 500, 3);

        // After this point power is lowered
        // This wraps around to the begining of the function
        ent.Comp.PowerLoss = Math.Min(powerReduction * ent.Comp.PowerlossInhibitor, ent.Comp.Power * 0.83f * ent.Comp.PowerlossInhibitor);
        ent.Comp.Power = Math.Max(ent.Comp.Power - ent.Comp.PowerLoss, 0f);

        // Log the first powering of the supermatter
        if (ent.Comp.Power > 0 && !ent.Comp.HasBeenPowered)
            LogFirstPower(ent);
    }

    private static float GetMixtureModifier(GasMixture gasStorage, float totalMoles, Func<SupermatterGasData, float> getModifier)
    {
        var modifier = 0f;

        foreach (var (gas, data) in SupermatterConstants.GasData)
            modifier += gasStorage.GetMoles(gas) / totalMoles * getModifier(data);

        return modifier;
    }

    private void ProcessWaste(EntityUid uid, SupermatterComponent sm, float deltaTime, GasMixture mix)
    {
        if (sm.GasStorage is null)
            return;
        var gasReleased = sm.GasStorage.Clone();
        var wasteModifier = Math.Max(sm.GasWasteModifier, SupermatterConstants.GasWasteModifierMinimum);
        var maxWasteTemperature = 2500f * wasteModifier;

        // Psychological soothing can reduce the energy used for waste gasses and temperatures by up to 20%.
        var soothingFactor = 1f;
        if (_psychologicalSoothingReceiverQuery.TryComp(uid, out var psyReceiver))
            soothingFactor -= psyReceiver.SoothedCurrent * 0.2f;

        // This has to be differentiated with respect to time, since its going to be interacting with systems
        // that also differentiate. Basically, if we don't multiply by deltaTime, the supermatter will explode faster if your server's tickrate is higher.
        var energy = sm.Power * SupermatterConstants.ReactionPowerModifier * soothingFactor * deltaTime;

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

    private void ProcessRadiation(Entity<SupermatterComponent> ent, float transmissionBonus, float waterVaporProportion)
    {
        if (!_radiationSourceQuery.TryComp(ent.Owner, out var rad))
            return;

        var h2OBonus = 1 - waterVaporProportion * 0.25f;
        transmissionBonus *= h2OBonus;

        // Irradiate stuff

        rad.Intensity =
            ent.Comp.RadsBase +
            ent.Comp.Power * Math.Max(0, 1f + transmissionBonus / 10f) * 0.003f * ent.Comp.RadsModifier;

        rad.Slope = Math.Clamp(rad.Intensity / 15, 0.2f, 1f);
    }

    private static float ConvertMiasmaToMatterPower(GasMixture gasStorage, float ammoniaProportion, float powerRatio, float totalMoles)
    {
        var ammoniaPartialPressure = gasStorage.Pressure * ammoniaProportion;

        var consumedMiasma = Math.Clamp((ammoniaPartialPressure - SupermatterConstants.AmmoniaConsumptionPressure) /
                                        (ammoniaPartialPressure + SupermatterConstants.AmmoniaPressureScaling) *
                                        (1 + powerRatio * SupermatterConstants.AmmoniaGasMixScaling),
            0f, 1f);

        consumedMiasma *= ammoniaProportion * totalMoles;

        if (consumedMiasma < Atmospherics.GasMinMoles)
            return 0f;

        gasStorage.AdjustMoles(Gas.Ammonia, -consumedMiasma);
        return consumedMiasma * SupermatterConstants.AmmoniaPowerGain;
    }
}

using Content.Server.Atmos.EntitySystems;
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
    [Dependency] private readonly AtmosphereSystem _atmosphere = default!;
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

        var environment = _atmosphere.GetContainingMixture(ent.Owner, excite: true);
        ent.Comp.GasStorage = environment != null ? environment.RemoveRatio(ent.Comp.GasEfficiency) : GasMixture.SpaceGas;

        // TODO actually have everything process by dt
        var soothing = _psychologicalSoothingReceiverQuery.TryComp(ent, out var psy) ? psy.SoothedCurrent : 0f;
        var newPower = ProcessNewPower((ent, ent.Comp, stagedThreshold));
        var powerDecay = GetPowerDecay(ent, newPower);
        var power = Math.Max(newPower - powerDecay, 0f);
        StagedThreshold.SetCurrentValue((ent, stagedThreshold), power, SupermatterConstants.PowerKey);

        // Power without decay is being used for radiation and waste to match old behavior
        ProcessRadiation(ent, newPower);
        ProcessWaste(environment, ent.Comp.GasStorage, newPower, soothing, args.dt);
        ProcessDamage((ent, ent.Comp, stagedThreshold), power, soothing);
        ent.Comp.Status = GetStatus((ent, ent.Comp, stagedThreshold));

        if (!ent.Comp.HasBeenPowered && power > 0)
            LogFirstPower(ent);
        if (ent.Comp.Status != SupermatterStatusType.Delaminating)
            ent.Comp.PreferredDelamination = GetPreferredDelamination(ent, power);
    }

    private float ProcessNewPower(Entity<SupermatterComponent, StagedThresholdComponent> ent)
    {
        // TotalMoles actually does a horizontal add so we can just store that value instead of recalculating it 5+ times
        var absorbedMoles = ent.Comp1.GasStorage.TotalMoles;

        // No less then zero, and no greater then one, we use this to do explosions and heat to power transfer.
        var powerRatio = Math.Clamp(GetMixtureModifier(ent.Comp1.GasStorage, absorbedMoles, data => data.PowerMixRatio), 0.0f, 1.0f);

        // Miasma is really just microscopic particulate. It gets consumed like anything else that touches the crystal.
        ent.Comp1.MatterPower += GetAmmoniaToMatterPower(ent, absorbedMoles, powerRatio);

        var addedPower = GetHeatPower(powerRatio, ent.Comp1.GasStorage.Temperature);
        if (ent.Comp1.MatterPower > 0f)
            addedPower += GetAbsorbedMatterPower(ent);

        return addedPower + StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.PowerKey);
    }

    private static float GetAmmoniaToMatterPower(Entity<SupermatterComponent> ent, float totalMoles, float powerRatio)
    {
        // TODO this needs more splitting up
        // also move these if checks to the processnewpower method
        if (ent.Comp.GasEfficiency <= 0f)
            return 0f;

        var ammoniaRatio = GetGasRatio(ent.Comp.GasStorage, totalMoles, Gas.Ammonia);
        var gasEfficiency = Math.Min(ent.Comp.GasEfficiency, 1f);
        var ammoniaPartialPressure = ent.Comp.GasStorage.Pressure / gasEfficiency * ammoniaRatio;
        if (ammoniaPartialPressure <= SupermatterConstants.AmmoniaConsumptionPressure)
            return 0f;

        var ammoniaPressureConsumption = ammoniaPartialPressure - SupermatterConstants.AmmoniaConsumptionPressure;
        var ammoniaPressureScaling = ammoniaPartialPressure + SupermatterConstants.AmmoniaPressureScaling;

        var ammoniaPowerMixScaling = 1 + powerRatio * SupermatterConstants.AmmoniaGasMixScaling;
        var consumedAmmonia = Math.Clamp(ammoniaPressureConsumption / ammoniaPressureScaling * ammoniaPowerMixScaling, 0f, 1f);

        consumedAmmonia *= ammoniaRatio * totalMoles;
        if (consumedAmmonia < Atmospherics.GasMinMoles)
            return 0f;

        ent.Comp.GasStorage.AdjustMoles(Gas.Ammonia, -consumedAmmonia);
        return consumedAmmonia * SupermatterConstants.AmmoniaPowerGain;
    }

    private static float GetAbsorbedMatterPower(Entity<SupermatterComponent> ent)
    {
        // We base our removed power off 1/10 the matter power.
        var possibleConvertedMatterPower = ent.Comp.MatterPower / SupermatterConstants.MatterPowerConversionDivisor;
        var convertedMatter = Math.Max(possibleConvertedMatterPower, SupermatterConstants.MatterPowerConversionMin);
        ent.Comp.MatterPower = Math.Max(ent.Comp.MatterPower - convertedMatter, 0);

        return convertedMatter;
    }

    private static float GetHeatPower(float powerRatio, float temperature)
    {
        // Based on gas mix, makes the power more based on heat or less effected by heat
        var tempFactor = powerRatio > SupermatterConstants.HeatEffectivenessPowerRatio
            ? SupermatterConstants.HeatEffectivenessPowerRatioAbove
            : SupermatterConstants.HeatEffectivenessPowerRatioBelow;

        // If there is more frezon and N2 than anything else, we receive no power increase from heat
        return temperature * tempFactor / Atmospherics.T0C * powerRatio;
    }

    private static float GetPowerDecay(Entity<SupermatterComponent> ent, float power)
    {
        var absorbedMoles = ent.Comp.GasStorage.TotalMoles;

        // Ramps up or down in increments up to the Co2 gas ratio
        // Given infinite time, the value will equal the Co2 gas ratio
        // Some value from 0-1
        var co2Ratio = GetGasRatio(ent.Comp.GasStorage, absorbedMoles, Gas.CarbonDioxide);
        var co2Change = Math.Clamp(co2Ratio - ent.Comp.PowerDecayDynamicScaling,
                                    -SupermatterConstants.PowerDecayCo2MaxChange,
                                    SupermatterConstants.PowerDecayCo2MaxChange);
        ent.Comp.PowerDecayDynamicScaling = Math.Clamp(ent.Comp.PowerDecayDynamicScaling + co2Change, 0f, 1f);

        // We take the mol count, and scale it to be our inhibitor
        var moleScaling = absorbedMoles / SupermatterConstants.PowerDecayMoleScalingDivisor;
        ent.Comp.PowerDecayInhibitor = Math.Clamp(1 - ent.Comp.PowerDecayDynamicScaling * moleScaling, 0f, 1f);

        var powerDecayBase = MathF.Pow(power / SupermatterConstants.PowerDecayDivisor, SupermatterConstants.PowerDecayExponent);

        // BIG TODO LOOK AT THIS FOR DT USAGE
        return Math.Clamp(powerDecayBase * ent.Comp.PowerDecayInhibitor, 0f, power * 0.83f * ent.Comp.PowerDecayInhibitor);
    }

    private void ProcessRadiation(Entity<SupermatterComponent> ent, float power)
    {
        if (!_radiationSourceQuery.TryComp(ent, out var rad))
            return;

        var transmissionScaling = GetTransmissionScaling(ent.Comp.GasStorage);

        var powerRads = power * SupermatterConstants.RadiationPowerScaling;
        var scaledPowerRads = powerRads * transmissionScaling * ent.Comp.RadiationPowerScaling;

        rad.Intensity = ent.Comp.RadiationBase + scaledPowerRads;
        var slope = rad.Intensity / SupermatterConstants.RadiationSlopeDivisor;
        rad.Slope = Math.Clamp(slope, SupermatterConstants.RadiationSlopeMin, SupermatterConstants.RadiationSlopeMax);
    }

    private static float GetTransmissionScaling(GasMixture gasStorage)
    {
        var absorbedMoles = gasStorage.TotalMoles;

        var h2ORatio = GetGasRatio(gasStorage, absorbedMoles, Gas.WaterVapor);
        var h2OScaling = MathHelper.Lerp(SupermatterConstants.TransmissionH2OStart, SupermatterConstants.TransmissionH2OEnd, h2ORatio);

        var transmissionBonus = GetMixtureModifier(gasStorage, absorbedMoles, data => data.TransmitModifier);
        transmissionBonus *= h2OScaling;

        var transmissionBonusScaling = transmissionBonus / SupermatterConstants.TransmissionBonusDivisor;
        return Math.Max(0, transmissionBonusScaling + SupermatterConstants.TransmissionBaseScaling);
    }

    private void ProcessWaste(GasMixture? environment, GasMixture gasStorage, float power, float soothing, float deltaTime)
    {
        if (environment == null)
            return;

        // Psychological soothing can reduce the energy used for waste gasses and temperatures
        var soothingScaling = MathHelper.Lerp(SupermatterConstants.WasteSoothingStart, SupermatterConstants.WasteSoothingEnd, soothing);

        // This has to be differentiated with respect to time, since its going to be interacting with systems
        // that also differentiate. Basically, if we don't multiply by deltaTime, the supermatter will explode faster if your server's tickrate is higher.
        var energy = power * SupermatterConstants.WastePowerScaling * soothingScaling * deltaTime;

        var gasReleased = GetReleaseGas(gasStorage, energy);

        // Release the waste
        _atmosphere.Merge(environment, gasReleased);
    }

    private static GasMixture GetReleaseGas(GasMixture gasStorage, float energy)
    {
        var gasReleased = gasStorage.Clone();
        var wasteModifier = Math.Max(GetMixtureModifier(gasStorage, gasStorage.TotalMoles, data => data.WasteModifier), SupermatterConstants.ReleaseGasModifierMin);
        var maxWasteTemperature = wasteModifier * SupermatterConstants.ReleaseGasMaxTemperatureScaling;

        if (gasReleased.Temperature < maxWasteTemperature)
        {
            // Keep in mind we are only adding this temperature to (efficiency)% of the one tile the rock is on.
            // An increase of 4°C at 25% efficiency here results in an increase of 1°C / (#tilesincore) overall.
            gasReleased.Temperature += energy * wasteModifier / SupermatterConstants.ReleaseGasTemperatureDivisor;
            gasReleased.Temperature = Math.Min(gasReleased.Temperature, maxWasteTemperature);
        }

        gasReleased.AdjustMoles(
            Gas.Plasma,
            Math.Max(energy * wasteModifier / SupermatterConstants.ReleaseGasPlasmaDivisor, 0f));
        gasReleased.AdjustMoles(
            Gas.Oxygen,
            Math.Max((energy + gasReleased.Temperature * wasteModifier - Atmospherics.T0C) / SupermatterConstants.ReleaseGasOxygenDivisor, 0f));

        return gasReleased;
    }

    private void ProcessDamage(Entity<SupermatterComponent, StagedThresholdComponent> ent, float power, float soothing)
    {
        ent.Comp1.DamageArchived = StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.DamageKey);

        var absorbedMoles = ent.Comp1.GasStorage.TotalMoles;
        var delaminationThreshold = StagedThreshold.GetHighestThresholdValue((ent, ent.Comp2), SupermatterConstants.DamageKey);

        // We're in space or there is no gas to process
        if (absorbedMoles < Atmospherics.GasMinMoles)
        {
            var voidDamage = SupermatterConstants.DamageMaxPerProcessing * delaminationThreshold / SupermatterConstants.DamageVoidDivisor;
            StagedThreshold.ChangeCurrentValue((ent, ent.Comp2), voidDamage, SupermatterConstants.DamageKey);
            return;
        }

        var totalDamage = 0f;
        totalDamage += GetPowerDamage((ent, ent.Comp2), power);
        totalDamage += GetMoleDamage(absorbedMoles);

        var temperature = ent.Comp1.GasStorage.Temperature;
        totalDamage += GetHeatDamage(ent.Comp1.GasStorage, absorbedMoles, temperature);

        if (absorbedMoles < SupermatterConstants.MolesDamageThreshold)
            totalDamage += GetHeatHealing(temperature, soothing);

        var damage = Math.Min(totalDamage, SupermatterConstants.DamageMaxPerProcessing * delaminationThreshold);
        StagedThreshold.ChangeCurrentValue((ent, ent.Comp2), damage, SupermatterConstants.DamageKey);
    }

    private float GetPowerDamage(Entity<StagedThresholdComponent> ent, float power)
    {
        // Power only starts affecting damage when above initial threshold
        var powerThreshold = StagedThreshold.GetLowestThresholdValue(ent.AsNullable(), SupermatterConstants.PowerKey);
        var powerAboveThreshold = Math.Max(power - powerThreshold, 0f);

        return powerAboveThreshold / SupermatterConstants.PowerDamageDivisor;
    }

    private static float GetMoleDamage(float absorbedMoles)
    {
        // Mol count only starts affecting damage when it is above mole penalty threshold
        var molesAboveThreshold = Math.Max(absorbedMoles - SupermatterConstants.MolesDamageThreshold, 0f);
        return molesAboveThreshold / SupermatterConstants.MolesDamageDivisor;
    }

    private static float GetHeatDamage(GasMixture gasStorage, float absorbedMoles, float temperature)
    {
        var molesHeatScaling = Math.Clamp(absorbedMoles / SupermatterConstants.HeatMolesScalingDivisor,
                                            SupermatterConstants.HeatMolesScalingMin,
                                            1f);
        var heat = temperature * molesHeatScaling;

        // Affects the damage heat does to the crystal
        var heatResistance = Math.Max(GetMixtureModifier(gasStorage, absorbedMoles, data => data.HeatResistance), 1);
        var heatThreshold = SupermatterConstants.HeatDamageThresholdK * heatResistance;

        var heatAboveThreshold = Math.Max(heat - heatThreshold, 0f);

        // More moles of gases are harder to heat than fewer, so let's scale heat damage around them
        var molesHeatDamageScaling = Math.Max(absorbedMoles / SupermatterConstants.HeatMolesDamageScalingDivisor,
                                                SupermatterConstants.HeatMolesDamageScalingMin);

        return heatAboveThreshold * molesHeatDamageScaling / SupermatterConstants.HeatDamageDivisor;
    }

    private static float GetHeatHealing(float temperature, float soothing)
    {
        // Only has a net positive effect when the temp is below the temp threshold
        // Psychologists increase this temp min
        var soothingBonus = soothing * SupermatterConstants.HeatHealingSoothingScaling;

        var heatHealingThreshold = SupermatterConstants.HeatDamageThresholdK + soothingBonus;
        var heatHealingBelowThreshold = Math.Min(temperature - heatHealingThreshold, 0f);

        return heatHealingBelowThreshold / SupermatterConstants.HeatHealingDivisor;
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

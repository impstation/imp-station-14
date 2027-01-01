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
        if (!_stagedThresholdQuery.TryComp(ent, out var threshold))
            return;

        var environment = _atmosphere.GetContainingMixture(ent.Owner, excite: true);
        ent.Comp.GasStorage = environment != null ? environment.RemoveRatio(ent.Comp.GasEfficiency) : GasMixture.SpaceGas;

        var soothing = _psychologicalSoothingReceiverQuery.TryComp(ent, out var psy) ? psy.SoothedCurrent : 0f;
        var newPower = ProcessNewPower((ent, ent.Comp, threshold), args.dt);
        var power = ProcessPowerDecay(ent, newPower, args.dt);
        StagedThreshold.SetCurrentValue((ent, threshold), power, SupermatterConstants.PowerKey);

        // Power without decay is being used for radiation and waste to match old behavior
        // TODO: mabye mirror some TG changes?
        ProcessRadiation(ent, newPower);
        ProcessWaste(environment, ent.Comp.GasStorage, newPower, soothing, args.dt);
        ProcessDamage((ent, ent.Comp, threshold), power, soothing, args.dt);
        ent.Comp.Status = GetStatus((ent, ent.Comp, threshold));

        if (!ent.Comp.HasBeenPowered && power > 0)
            LogFirstPower(ent);
        if (ent.Comp.Status != SupermatterStatusType.Delaminating)
            ent.Comp.PreferredDelamination = GetPreferredDelamination(ent, power);
    }

    private float ProcessNewPower(Entity<SupermatterComponent, StagedThresholdComponent> ent, float dt)
    {
        // TotalMoles actually does a horizontal add so we can just store that value instead of recalculating it 5+ times
        var absorbedMoles = ent.Comp1.GasStorage.TotalMoles;

        // No less then zero, and no greater then one, we use this to do explosions and heat to power transfer.
        var powerRatio = Math.Clamp(GetMixtureModifier(ent.Comp1.GasStorage, absorbedMoles, data => data.PowerMixRatio), 0.0f, 1.0f);

        // Miasma is really just microscopic particulate. It gets consumed like anything else that touches the crystal.
        ent.Comp1.MatterPower += ProcessAmmonia(ent, absorbedMoles, powerRatio, dt);

        var addedPower = GetHeatPower(powerRatio, ent.Comp1.GasStorage.Temperature, dt);
        if (ent.Comp1.MatterPower > 0f)
            addedPower += ProcessMatterPower(ent, dt);

        return addedPower + StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.PowerKey);
    }

    private static float ProcessAmmonia(Entity<SupermatterComponent> ent, float absorbedMoles, float powerRatio, float dt)
    {
        if (ent.Comp.GasEfficiency <= 0f)
            return 0f;

        var ratio = GetGasRatio(ent.Comp.GasStorage, absorbedMoles, Gas.Ammonia);
        var partialPressure = ent.Comp.GasStorage.Pressure / ent.Comp.GasEfficiency * ratio;
        if (partialPressure <= SupermatterConstants.AmmoniaPressureThreshold)
            return 0f;

        var pressureAboveThreshold = partialPressure - SupermatterConstants.AmmoniaPressureThreshold;
        var pressureScaling = partialPressure + SupermatterConstants.AmmoniaPressureOffset;

        var powerMixScaling = MathHelper.Lerp(1f, SupermatterConstants.AmmoniaPowerMixScaling, powerRatio);
        var baseConsumedScaling = Math.Clamp(pressureAboveThreshold / pressureScaling * powerMixScaling, 0f, 1f);
        var consumedScaling = Math.Clamp(baseConsumedScaling * dt * SupermatterConstants.AmmoniaConsumedScaling, 0f, 1f);

        var consumed = absorbedMoles * consumedScaling * ratio;
        if (consumed < Atmospherics.GasMinMoles)
            return 0f;

        ent.Comp.GasStorage.AdjustMoles(Gas.Ammonia, -consumed);
        return consumed * SupermatterConstants.AmmoniaMatterPowerPerMole;
    }

    private static float GetHeatPower(float powerRatio, float temperature, float dt)
    {
        // Based on gas mix, makes the power more based on heat or less effected by heat
        var heatFactor = powerRatio > SupermatterConstants.HeatPowerRatioThreshold
            ? SupermatterConstants.HeatPowerAboveThreshold
            : SupermatterConstants.HeatPowerBelowThreshold;

        // If there is more frezon and N2 than anything else, we receive no power increase from heat
        return temperature * heatFactor / Atmospherics.T0C * powerRatio * dt;
    }

    private static float ProcessMatterPower(Entity<SupermatterComponent> ent, float dt)
    {
        var baseConverted = ent.Comp.MatterPower / SupermatterConstants.MatterPowerConversionDivisor;
        var converted = Math.Max(baseConverted, SupermatterConstants.MatterPowerMinConversion) * dt;

        ent.Comp.MatterPower = Math.Max(ent.Comp.MatterPower - converted, 0);
        return converted;
    }

    private static float ProcessPowerDecay(Entity<SupermatterComponent> ent, float power, float dt)
    {
        var absorbedMoles = ent.Comp.GasStorage.TotalMoles;

        // Ramps up or down in increments up to the Co2 gas ratio
        // Given infinite time, the value will equal the Co2 gas ratio
        // Some value from 0-1
        var carbonDioxideRatio = GetGasRatio(ent.Comp.GasStorage, absorbedMoles, Gas.CarbonDioxide);
        var maxDynamicScalingChange = SupermatterConstants.PowerDecayDynamicScalingMaxChange * dt;
        var dynamicScalingChange = Math.Clamp(carbonDioxideRatio - ent.Comp.PowerDecayDynamicScaling,
                                                -maxDynamicScalingChange,
                                                maxDynamicScalingChange);
        ent.Comp.PowerDecayDynamicScaling = Math.Clamp(ent.Comp.PowerDecayDynamicScaling + dynamicScalingChange, 0f, 1f);

        // We take the mol count, and scale it to be our inhibitor
        var inhibitorMolesScaling = absorbedMoles / SupermatterConstants.PowerDecayInhibitorMolesDivisor;
        ent.Comp.PowerDecayInhibitor = Math.Clamp(ent.Comp.PowerDecayDynamicScaling * inhibitorMolesScaling, 0f, 1f);

        // TODO: this curve differs based on dt
        var maxPowerDecay = power * SupermatterConstants.PowerDecayMaxScaling;
        var basePowerDecay = MathF.Pow(power / SupermatterConstants.PowerDecayDivisor, SupermatterConstants.PowerDecayExponent);
        var clampedPowerDecay = Math.Min(basePowerDecay, maxPowerDecay);
        var powerDecay = MathHelper.Lerp(clampedPowerDecay * dt, 0f, ent.Comp.PowerDecayInhibitor);

        // TODO: https://github.com/tgstation/tgstation/pull/67515, https://github.com/tgstation/tgstation/pull/67982
        // Implementing gets complicated due to needing to factor in dt, with there being a possible change in threshold mid dt
        return Math.Max(power - powerDecay, 0f);
    }

    private void ProcessRadiation(Entity<SupermatterComponent> ent, float power)
    {
        if (!_radiationSourceQuery.TryComp(ent, out var rad))
            return;

        var transmissionScaling = GetTransmissionScaling(ent.Comp.GasStorage);

        var powerRadiation = power * SupermatterConstants.RadiationPerPower;
        var scaledPowerRadiation = powerRadiation * transmissionScaling * ent.Comp.RadiationPowerScaling;

        rad.Intensity = ent.Comp.RadiationBase + scaledPowerRadiation;
        var slope = rad.Intensity / SupermatterConstants.RadiationSlopeDivisor;
        rad.Slope = Math.Clamp(slope, SupermatterConstants.RadiationMinSlope, SupermatterConstants.RadiationMaxSlope);
    }

    private static float GetTransmissionScaling(GasMixture gasStorage)
    {
        var absorbedMoles = gasStorage.TotalMoles;

        var waterVaporRatio = GetGasRatio(gasStorage, absorbedMoles, Gas.WaterVapor);
        var waterVaporScaling = MathHelper.Lerp(1f, SupermatterConstants.TransmissionWaterVaporScaling, waterVaporRatio);

        var modifier = GetMixtureModifier(gasStorage, absorbedMoles, data => data.TransmitModifier);
        modifier *= waterVaporScaling;

        var modifierBonus = modifier / SupermatterConstants.TransmissionModifierDivisor;
        return Math.Max(0, 1f + modifierBonus);
    }

    private void ProcessWaste(GasMixture? environment, GasMixture gasStorage, float power, float soothing, float dt)
    {
        if (environment == null)
            return;

        // Psychological soothing can reduce the energy used for waste gasses and temperatures
        var soothingScaling = MathHelper.Lerp(1f, SupermatterConstants.WasteSoothingScaling, soothing);

        // This has to be differentiated with respect to time, since its going to be interacting with systems
        // that also differentiate. Basically, if we don't multiply by dt, the supermatter will explode faster if your server's tickrate is higher.
        var energy = power * SupermatterConstants.WastePowerScaling * soothingScaling * dt;

        var waste = GetWasteGas(gasStorage, energy, dt);

        // Release the waste
        _atmosphere.Merge(environment, waste);
    }

    private static GasMixture GetWasteGas(GasMixture gasStorage, float energy, float dt)
    {
        var waste = gasStorage.Clone();
        var modifier = Math.Max(GetMixtureModifier(gasStorage, gasStorage.TotalMoles, data => data.WasteModifier),
                                SupermatterConstants.WasteMinModifier);
        var maxTemperature = modifier * SupermatterConstants.WasteMaxTemperatureScaling;

        if (waste.Temperature < maxTemperature)
        {
            // Keep in mind we are only adding this temperature to (efficiency)% of the one tile the rock is on.
            // An increase of 4°C at 25% efficiency here results in an increase of 1°C / (#tilesincore) overall.
            waste.Temperature += energy * modifier / SupermatterConstants.WasteTemperatureDivisor;
            waste.Temperature = Math.Min(waste.Temperature, maxTemperature);
        }

        waste.AdjustMoles(
            Gas.Plasma,
            Math.Max(energy * modifier / SupermatterConstants.WastePlasmaDivisor, 0f));

        var baseOxygenTemperatureEnergy = waste.Temperature * modifier - Atmospherics.T0C;
        var oxygenTemperatureEnergy = baseOxygenTemperatureEnergy * SupermatterConstants.WasteOxygenTemperatureScaling * dt;
        waste.AdjustMoles(
            Gas.Oxygen,
            Math.Max((energy + oxygenTemperatureEnergy) / SupermatterConstants.WasteOxygenDivisor, 0f));

        return waste;
    }

    private void ProcessDamage(Entity<SupermatterComponent, StagedThresholdComponent> ent, float power, float soothing, float dt)
    {
        ent.Comp1.LastDamage = StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.DamageKey);

        var absorbedMoles = ent.Comp1.GasStorage.TotalMoles;
        var delaminationThreshold = StagedThreshold.GetHighestThresholdValue((ent, ent.Comp2), SupermatterConstants.DamageKey);
        var maxDamage = SupermatterConstants.MaxDamageScaling * delaminationThreshold;

        // We're in space or there is no gas to process
        if (absorbedMoles < Atmospherics.GasMinMoles)
        {
            var voidDamage = maxDamage / 2f;
            StagedThreshold.ChangeCurrentValue((ent, ent.Comp2), voidDamage * dt, SupermatterConstants.DamageKey);
            return;
        }

        var totalDamage = 0f;
        totalDamage += GetPowerDamage((ent, ent.Comp2), power);
        totalDamage += GetMolesDamage(absorbedMoles);

        var temperature = ent.Comp1.GasStorage.Temperature;
        totalDamage += GetHeatDamage(ent.Comp1.GasStorage, absorbedMoles, temperature);

        if (absorbedMoles < SupermatterConstants.MolesDamageThreshold)
            totalDamage += GetHeatHealing(temperature, soothing);

        var damage = Math.Min(totalDamage, maxDamage);
        StagedThreshold.ChangeCurrentValue((ent, ent.Comp2), damage * dt, SupermatterConstants.DamageKey);
    }

    private float GetPowerDamage(Entity<StagedThresholdComponent> ent, float power)
    {
        // Power only starts affecting damage when above initial threshold
        var threshold = StagedThreshold.GetLowestThresholdValue(ent.AsNullable(), SupermatterConstants.PowerKey);
        var aboveThreshold = Math.Max(power - threshold, 0f);

        return aboveThreshold / SupermatterConstants.PowerDamageDivisor;
    }

    private static float GetMolesDamage(float absorbedMoles)
    {
        // Mol count only starts affecting damage when it is above mole penalty threshold
        var aboveThreshold = Math.Max(absorbedMoles - SupermatterConstants.MolesDamageThreshold, 0f);
        return aboveThreshold / SupermatterConstants.MolesDamageDivisor;
    }

    private static float GetHeatDamage(GasMixture gasStorage, float absorbedMoles, float temperature)
    {
        var molesScaling = Math.Clamp(absorbedMoles / SupermatterConstants.HeatMolesScalingDivisor,
                                            SupermatterConstants.HeatMinMolesScaling,
                                            1f);
        var scaledTemperature = temperature * molesScaling;

        // Affects the damage heat does to the crystal
        var resistance = Math.Max(GetMixtureModifier(gasStorage, absorbedMoles, data => data.HeatResistance), 1);
        var threshold = SupermatterConstants.HeatDamageThreshold * resistance;

        var aboveThreshold = Math.Max(scaledTemperature - threshold, 0f);

        // More moles of gases are harder to heat than fewer, so let's scale heat damage around them
        var molesDamageScaling = Math.Max(absorbedMoles / SupermatterConstants.HeatMolesDamageScalingDivisor,
                                                SupermatterConstants.HeatMinMolesDamageScaling);

        return aboveThreshold * molesDamageScaling / SupermatterConstants.HeatDamageDivisor;
    }

    private static float GetHeatHealing(float temperature, float soothing)
    {
        // Only has a net positive effect when the temp is below the temp threshold
        // Psychologists increase this temp min
        var threshold = MathHelper.Lerp(SupermatterConstants.HeatDamageThreshold,
                                        SupermatterConstants.HeatHealingSoothingThreshold,
                                        soothing);
        var belowThreshold = Math.Min(temperature - threshold, 0f);

        return belowThreshold / SupermatterConstants.HeatHealingDivisor;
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

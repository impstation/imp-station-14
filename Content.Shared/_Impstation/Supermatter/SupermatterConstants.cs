using System.Collections.Frozen;
using Content.Shared._Impstation.StagedThreshold;
using Content.Shared.Atmos;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.Supermatter;

/// <summary>
/// Class to store Supermatter constants.
/// </summary>
public static class SupermatterConstants
{
    #region Base

    /// <summary>
    /// Dictionary of gas values for the supermatter <see cref="Gas"/> <see cref="SupermatterGasData"/>
    /// </summary>
    public static readonly FrozenDictionary<Gas, SupermatterGasData> GasData = new Dictionary<Gas, SupermatterGasData>()
    {
        { Gas.Oxygen,           new(1.5f, 1f,    1f,  1f) },
        { Gas.Nitrogen,         new(0f,   -1.5f, -1f, 1f) },
        { Gas.CarbonDioxide,    new(0f,   0.1f,  1f,  1f) },
        { Gas.Plasma,           new(4f,   15f,   1f,  1f) },
        { Gas.Tritium,          new(30f,  10f,   1f,  1f) },
        { Gas.WaterVapor,       new(2f,   12f,   1f,  1f) },
        { Gas.Ammonia,          new(0f,   1f,    1f , 1f) },
        { Gas.NitrousOxide,     new(0f,   -5f,   -1f, 6f) },
        { Gas.Frezon,           new(3f,   -10f,  -1f, 1f) },
    }.ToFrozenDictionary();

    // public static readonly FrozenDictionary<ProtoId<StagedThresholdPrototype>, SupermatterLightningPowerThreshold> PowerThresholds = new Dictionary<ProtoId<StagedThresholdPrototype>, SupermatterLightningPowerThreshold>()
    // {
    //     { "Warning",    new(2, "SupermatterLightning") },
    //     { "Danger",     new(1, "SupermatterLightningCharged") },
    //     { "Critical",   new(1, "SupermatterLightningSupercharged") },
    // }.ToFrozenDictionary();

    public const string DamageKey = "damage";
    public const string PowerKey = "power";

    #endregion

    #region Power

    /// <summary>
    /// The minimum pressure for ammonia to begin being consumed.
    /// </summary>
    public const float AmmoniaPressureThreshold = Atmospherics.OneAtmosphere * 0.01f;

    /// <summary>
    /// How the amount of ammonia consumed scales with partial pressure.
    /// </summary>
    public const float AmmoniaPressureOffset = Atmospherics.OneAtmosphere * 0.05f;
    public const float AmmoniaPowerMixScaling = 1.3f;
    public const float AmmoniaConsumedScaling = 1.7f;

    /// <summary>
    /// The amount of matter power generated for every mole of ammonia consumed.
    /// </summary>
    public const float AmmoniaMatterPowerPerMole = 10f;

    /// <summary>
    /// The divisor on the amount of matter power that is converted into power per second.
    /// </summary>
    public const float MatterPowerConversionDivisor = 6f;
    public const float MatterPowerMinConversion = 65f;

    public const float HeatPowerRatioThreshold = 0.8f;
    public const float HeatPowerAboveThreshold = 85f;
    public const float HeatPowerBelowThreshold = 50f;

    public const float PowerDecayDynamicScalingMaxChange = 0.03f;
    public const float PowerDecayInhibitorMolesDivisor = 20f;

    public const float PowerDecayDivisor = 420f;
    public const float PowerDecayExponent = 3f;
    public const float PowerDecayMaxScaling = 1.4f;

    #endregion

    #region Radiation

    public const float TransmissionWaterVaporScaling = 0.75f;
    public const float TransmissionModifierDivisor = 10f;

    public const float RadiationPerPower = 0.003f;
    public const float RadiationSlopeDivisor = 15f;
    public const float RadiationMinSlope = 0.2f;
    public const float RadiationMaxSlope = 1f;

    #endregion

    #region Waste

    public const float WasteSoothingScaling = 0.8f;

    /// <summary>
    /// Scaling on power used for the released waste
    /// </summary>
    public const float WastePowerScaling = 1.1f;

    /// <summary>
    /// The minimum gas waste modifier value
    /// </summary>
    public const float WasteMinModifier = 0.5f;
    public const float WasteMaxTemperatureScaling = 2500f;

    /// <summary>
    /// Divisor on the amount that atmospheric reactions increase the waste temperature.
    /// </summary>
    public const float WasteTemperatureDivisor = 5f;

    /// <summary>
    /// Divisor on the amount of plasma released during atmospheric reactions.
    /// </summary>
    public const float WastePlasmaDivisor = 750f;

    public const float WasteOxygenTemperatureScaling = 1.7f;

    /// <summary>
    /// Divisor on the amount of oxygen released during atmospheric reactions.
    /// </summary>
    public const float WasteOxygenDivisor = 325f;

    #endregion

    #region Damage

    public const float PowerDamageDivisor = 1200f;

    /// <summary>
    /// Above will take damage from moles
    /// Below this threshold, the supermatter can heal damage.
    /// </summary>
    public const float MolesDamageThreshold = 600f;
    public const float MolesDamageDivisor = 120f;

    public const float HeatMolesScalingDivisor = 200f;
    public const float HeatMinMolesScaling = 0.5f;

    /// <summary>
    /// Maximum safe operational temperature in Kelvin.
    /// Supermatter begins taking heat damage above this temperature, not factoring in heat resistance.
    /// </summary>
    public const float HeatDamageThreshold = Atmospherics.T0C + 40f;

    public const float HeatMolesDamageScalingDivisor = 350f;
    public const float HeatMinMolesDamageScaling = 0.25f;

    /// <summary>
    /// Divisor on the amount of damage that the supermatter takes from absorbing hot gas.
    /// </summary>
    public const float HeatDamageDivisor = 360f;

    public const float HeatHealingSoothingThreshold = HeatDamageThreshold + 45f;
    public const float HeatHealingDivisor = 90f;

    /// <summary>
    /// The maximum amount of damage the supermatter can take per second, proportional to <see cref="StagedThresholdComponent"/> and dt
    /// </summary>
    public const float MaxDamageScaling = 0.0035f;

    #endregion

    #region Gravity

    public const float GravityMolesDivisor = 500f;

    public const float GravityRangeStart = 0.5f;
    public const float GravityRangeEnd = 10f;
    public const float GravityRadialStart = 1f;
    public const float GravityRadialEnd = 100f;

    public const float GravityTangentialStart = 0.1f;
    public const float GravityTangentialEnd = 50f;

    public const float GravityMaxPulseStart = 15f;
    public const float GravityMaxPulseEnd = 3f;
    public const float GravityMinPulse = 0.5f;

    #endregion

    #region Collision

    public const float CollisionMobBasePower = 200f;
    public const float CollisionSinguloFoodExponent = 3f;
    public const float CollisionSinguloFoodDivisor = 2f;

    #endregion

    #region Status

    public static readonly FrozenDictionary<ProtoId<StagedThresholdPrototype>, SupermatterStatusType> StatusDamagedThresholds = new Dictionary<ProtoId<StagedThresholdPrototype>, SupermatterStatusType>()
    {
        { "Warning", SupermatterStatusType.Warning },
        { "Danger", SupermatterStatusType.Danger },
        { "Emergency", SupermatterStatusType.Emergency },
        { "Critical", SupermatterStatusType.Delaminating },
    }.ToFrozenDictionary();

    public const float StatusMinCautionTemperature = Atmospherics.T0C + (HeatDamageThreshold - Atmospherics.T0C) * 0.8f;
    public const float StatusMinActivePower = 5f;

    #endregion

    #region Misc

    public const float AccentSoundDamageDivisor = 800f;

    public const float AnnouncementMinPowerDecayInhibitor = 0.5f;

    #endregion
}

public readonly record struct SupermatterGasData(float TransmitModifier, float WasteModifier, float PowerMixRatio, float HeatResistance)
{
    /// <summary>
    /// Multiplied with the supermatter's power to determine rads
    /// </summary>
    public readonly float TransmitModifier = TransmitModifier;

    /// <summary>
    /// Affects the amount of oxygen and plasma that is released during supermatter reactions, as well as the heat generated
    /// </summary>
    public readonly float WasteModifier = WasteModifier;

    /// <summary>
    /// Affects the amount of power generated by the supermatter
    /// </summary>
    public readonly float PowerMixRatio = PowerMixRatio;

    /// <summary>
    /// Affects the supermatter's resistance to temperature
    /// </summary>
    public readonly float HeatResistance = HeatResistance;
}

[Serializable, NetSerializable]
public enum SupermatterStatusType : sbyte
{
    Error = -1,
    Inactive = 0,
    Normal = 1,
    Caution = 2,
    Warning = 3,
    Danger = 4,
    Emergency = 5,
    Delaminating = 6
}

// public readonly record struct SupermatterLightningPowerThreshold(int Zaps, EntProtoId LightningPrototype)
// {
//     /// <summary>
//     /// The number of zaps to add if this threshold is met.
//     /// </summary>
//     public readonly int Zaps = Zaps;

//     /// <summary>
//     /// The prototype of the lightning entity to spawn.
//     /// </summary>
//     public readonly EntProtoId LightningPrototype = LightningPrototype;
// }

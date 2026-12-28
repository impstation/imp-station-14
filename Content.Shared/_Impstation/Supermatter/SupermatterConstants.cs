using System.Collections.Frozen;
using Content.Shared._Impstation.StagedThreshold;
using Content.Shared.Atmos;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.Supermatter;

/// <summary>
///     Class to store Supermatter constants.
/// </summary>
public static class SupermatterConstants
{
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

    public static readonly FrozenDictionary<ProtoId<StagedThresholdPrototype>, SupermatterStatusType> DamagedThresholds = new Dictionary<ProtoId<StagedThresholdPrototype>, SupermatterStatusType>()
    {
        { "Warning", SupermatterStatusType.Warning },
        { "Danger", SupermatterStatusType.Danger },
        { "Emergency", SupermatterStatusType.Emergency },
        { "Critical", SupermatterStatusType.Delaminating },
    }.ToFrozenDictionary();

    public static readonly FrozenDictionary<ProtoId<StagedThresholdPrototype>, SupermatterLightningPowerThreshold> PowerThresholds = new Dictionary<ProtoId<StagedThresholdPrototype>, SupermatterLightningPowerThreshold>()
    {
        { "Warning",    new(2, "SupermatterLightning") },
        { "Danger",     new(1, "SupermatterLightningCharged") },
        { "Critical",   new(1, "SupermatterLightningSupercharged") },
    }.ToFrozenDictionary();

    public const string DamageKey = "damage";
    public const string PowerKey = "power";

    /// <summary>
    /// The maximum amount of damage the supermatter can take in a single cycle, proportional to <see cref="StagedThresholdComponent"/>
    /// </summary>
    public const float MaximumDamagePerCycle = 0.002f;

    /// <summary>
    /// The minimum functional value of <see cref="GasWasteModifier"/>.
    /// </summary>
    public const float GasWasteModifierMinimum = 0.5f;

    /// <summary>
    /// The minimum pressure for a pure ammonia atmosphere to begin being consumed.
    /// </summary>
    public const float AmmoniaConsumptionPressure = Atmospherics.OneAtmosphere * 0.01f;

    /// <summary>
    /// How the amount of ammonia consumed per tick scales with partial pressure.
    /// </summary>
    public const float AmmoniaPressureScaling = Atmospherics.OneAtmosphere * 0.05f;

    /// <summary>
    /// How much the amount of ammonia consumed per tick scales with the gas mix power ratio.
    /// </summary>
    public const float AmmoniaGasMixScaling = 0.3f;

    /// <summary>
    /// The amount of matter power generated for every mole of ammonia consumed.
    /// </summary>
    public const float AmmoniaPowerGain = 30f;

    /// <summary>
    /// Maximum safe operational temperature in degrees Celsius.
    /// Supermatter begins taking damage above this temperature.
    /// </summary>
    public const float HeatPenaltyThreshold = 40f;

    /// <summary>
    /// The percentage of the supermatter's matter power that is converted into power each atmos tick.
    /// </summary>
    public const float MatterPowerConversion = 10f;

    /// <summary>
    /// Divisor on the amount of damage that the supermatter takes from absorbing hot gas.
    /// </summary>
    public const float MoleHeatPenalty = 350f;

    /// <summary>
    /// Above this threshold the supermatter will delaminate into a singulo and take damage from gas moles.
    /// Below this threshold, the supermatter can heal damage.
    /// </summary>
    public const float MolePenaltyThreshold = 600f;

    /// <summary>
    /// Divisor on the amount of oxygen released during atmospheric reactions.
    /// </summary>
    public const float OxygenReleaseModifier = 325f;

    /// <summary>
    /// Divisor on the amount of plasma released during atmospheric reactions.
    /// </summary>
    public const float PlasmaReleaseModifier = 750f;

    /// <summary>
    /// Multiplier on the overall power produced during supermatter atmospheric reactions.
    /// </summary>
    public const float ReactionPowerModifier = 1.1f;

    /// <summary>
    /// Divisor on the amount that atmospheric reactions increase the supermatter's temperature.
    /// </summary>
    public const float ThermalReleaseModifier = 5f;

    public const float BaseMobMatterPower = 200f;

    public const float AccentSoundDamageDivisor = 800f;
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

public readonly record struct SupermatterLightningPowerThreshold(int Zaps, EntProtoId LightningPrototype)
{
    /// <summary>
    /// The number of zaps to add if this threshold is met.
    /// </summary>
    public readonly int Zaps = Zaps;

    /// <summary>
    /// The prototype of the lightning entity to spawn.
    /// </summary>
    public readonly EntProtoId LightningPrototype = LightningPrototype;
}

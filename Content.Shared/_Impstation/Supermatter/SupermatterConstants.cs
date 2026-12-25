using Content.Shared.Atmos;

namespace Content.Shared._Impstation.Supermatter;

/// <summary>
///     Class to store Supermatter constants.
/// </summary>
public static class SupermatterConstants
{
    /// <summary>
    /// The cutoff on power properly doing damage, pulling shit around, and delaminating into a tesla.
    /// The supermatter will also spawn anomalies, and gains +2 bolts of electricity.
    /// </summary>
    public const float PowerPenaltyThreshold = 5000f;

    /// <summary>
    /// Above this, the supermatter spawns anomalies at an increased rate, and gains +1 bolt of electricity.
    /// </summary>
    public const float SeverePowerPenaltyThreshold = 7000f;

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
    public const float ReactionPowerModifier = 0.55f;

    /// <summary>
    /// Divisor on the amount that atmospheric reactions increase the supermatter's temperature.
    /// </summary>
    public const float ThermalReleaseModifier = 5f;

    public const float RadsBase = 4f;
}

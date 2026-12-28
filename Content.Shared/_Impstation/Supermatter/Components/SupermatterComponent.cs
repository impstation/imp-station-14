using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared.Atmos;
using Content.Shared.Radio;
using Content.Shared.Whitelist;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared._Impstation.Supermatter.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState, AutoGenerateComponentPause]
public sealed partial class SupermatterComponent : Component
{
    #region Base

    /// <summary>
    /// The current status of the supermatter, used for alert sounds and the monitoring console
    /// </summary>
    [DataField, AutoNetworkedField]
    public SupermatterStatusType Status = SupermatterStatusType.Inactive;

    /// <summary>
    /// The supermatter's internal gas storage
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public GasMixture? GasStorage; // refac this having so many null checks is goofy

    [DataField]
    public EntityWhitelist? CollisionBlacklist;

    #endregion

    #region Prototypes

    [DataField]
    public EntProtoId CollisionResultPrototype = "Ash";


    [DataField]
    public List<ProtoId<SupermatterDelaminationPrototype>> EnabledDelaminations = new();

    #endregion

    #region Sounds

    [DataField]
    public SoundSpecifier DustSound = new SoundPathSpecifier("/Audio/_Impstation/Supermatter/supermatter.ogg");

    [DataField]
    public SoundSpecifier DistortSound = new SoundPathSpecifier("/Audio/_Impstation/Supermatter/charge.ogg");

    [DataField]
    public SoundSpecifier PullSound = new SoundPathSpecifier("/Audio/_Impstation/Supermatter/marauder.ogg");

    [DataField]
    public SoundSpecifier CalmAccent = new SoundCollectionSpecifier("SupermatterAccentNormal");

    [DataField]
    public SoundSpecifier DelamAccent = new SoundCollectionSpecifier("SupermatterAccentDelam");

    #endregion

    #region Processing

    /// <summary>
    /// The internal energy of the supermatter
    /// </summary>
    [DataField]
    public float Power;

    /// <summary>
    /// Takes the energy that supermatter collision generates and slowly turns it into actual power
    /// </summary>
    [DataField]
    public float MatterPower;

    /// <summary>
    /// The percentage of the gas on the supermatter's tile that is absorbed and evaluated each atmos tick. The absorbed gasses are stored in <see cref="GasStorage"/> until the next atmos tick.
    /// </summary>
    /// <remarks>Waste gasses are added to the evaluated gas mixture, and the new mixture is released after processing.</remarks>
    [DataField]
    public float GasEfficiency = 0.15f;

    /// <summary>
    /// Uses <see cref="PowerlossDynamicScaling"/> and <see cref="GasStorage"/> to lessen the effects of our powerloss functions
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public float PowerlossInhibitor = 1;

    /// <summary>
    /// Based on CO2 percentage, this slowly moves between 0 and 1.
    /// We use it to calculate <see cref="PowerlossInhibitor"/>.
    /// </summary>
    [DataField, ViewVariables]
    public float PowerlossDynamicScaling;

    /// <summary>
    /// Affects the amount of damage and minimum point at which the SM takes heat damage
    /// </summary>
    [DataField, ViewVariables]
    public float DynamicHeatResistance = 1;

    /// <summary>
    /// More moles of gases are harder to heat than fewer, so let's scale heat damage around them
    /// </summary>
    [DataField, ViewVariables]
    public float MoleHeatPenaltyThreshold; // this can be removed if atmos and damage communicate better

    /// <summary>
    /// The base number of rads produced by the crystal.
    /// </summary>
    [DataField]
    public float RadsBase = 4.0f;

    /// <summary>
    /// The multiplier used to scale the bonus rads produced by the supermatter.
    /// </summary>
    [DataField]
    public float RadsModifier = 1.0f;

    /// <summary>
    /// The waste modifier without the <see cref="GasWasteModifierMinimum"/> applied.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public float GasWasteModifier; // moved down to console only value probably

    #endregion

    #region Timing

    /// <summary>
    /// Time when the delamination will occur
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField, AutoNetworkedField]
    public TimeSpan? DelaminationTime;

    /// <summary>
    /// How long it takes in seconds for the supermatter to delaminate after reaching zero integrity
    /// </summary>
    [DataField]
    public TimeSpan DelaminationDelay = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Last time a supermatter accent sound was triggered
    /// </summary>
    [DataField]
    public TimeSpan AccentLastTime;

    /// <summary>
    /// Minimum time in seconds between supermatter accent sounds
    /// </summary>
    [DataField]
    public TimeSpan AccentMinCooldown = TimeSpan.FromSeconds(2);

    #endregion

    // IMP TODO: will get changed to use staged threshold sys in future
    #region Damage

    /// <summary>
    /// The amount of damage taken
    /// </summary>
    [DataField, AutoNetworkedField]
    public float Damage;

    /// <summary>
    /// The damage from before this cycle.
    /// Used to limit the damage we can take each cycle, and for safe alert.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly), AutoNetworkedField]
    public float DamageArchived;

    /// <summary>
    /// Supermatter Damage is multiplied by this value.
    /// </summary>
    [DataField]
    public float DamageMultiplier = 0.25f;

    [DataField, AutoNetworkedField]
    public ProtoId<SupermatterDelaminationPrototype>? ForcedDelamination;

    /// <summary>
    /// The preferred delamination
    /// </summary>
    [DataField, AutoNetworkedField, ViewVariables(VVAccess.ReadOnly)]
    public ProtoId<SupermatterDelaminationPrototype>? PreferredDelamination;

    [DataField]
    public ProtoId<SupermatterDelaminationPrototype> DefaultDelamination = "ExplosionSupermatterDelamination";

    #endregion

    #region Announcements

    /// <summary>
    /// Whether to suppress announcements for this supermatter.
    /// </summary>
    [DataField]
    public bool SuppressAnnouncements;

    /// <summary>
    /// The radio channel for supermatter alerts
    /// </summary>
    [DataField]
    public ProtoId<RadioChannelPrototype> Channel = "Engineering";

    /// <summary>
    /// Used for logging if the supermatter has been powered
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool HasBeenPowered;

    #endregion

    #region Console-Only Values

    /// <summary>
    /// The power decay of the supermatter, to be displayed on the monitoring console
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public float PowerLoss;

    /// <summary>
    /// The low temperature healing of the supermatter, to be displayed on the monitoring console
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public float HeatHealing;

    #endregion
}

/// <summary>
/// Raised when the supermatter starts the delamination process.
/// </summary>
[ByRefEvent]
public record struct SupermatterDelaminationStartedEvent;

/// <summary>
/// Raised when the supermatter cancels the delamination process.
/// </summary>
[ByRefEvent]
public record struct SupermatterDelaminationCancelledEvent;

/// <summary>
/// Raised when the supermatter finishes the delamination timer.
/// </summary>
[ByRefEvent]
public record struct SupermatterDelaminationEvent;

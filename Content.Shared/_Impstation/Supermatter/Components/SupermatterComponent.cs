using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared.Atmos;
using Content.Shared.Radio;
using Content.Shared.Whitelist;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared._Impstation.Supermatter.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState, AutoGenerateComponentPause]
public sealed partial class SupermatterComponent : Component
{
    #region Base

    /// <summary>
    /// The current status of the supermatter, used for alert sounds and the monitoring console
    /// </summary>
    [DataField]
    public SupermatterStatusType Status = SupermatterStatusType.Inactive;

    /// <summary>
    /// The supermatter's internal gas storage
    /// </summary>
    [DataField, ViewVariables]
    public GasMixture GasStorage = GasMixture.SpaceGas;

    [DataField]
    public EntityWhitelist? CollisionBlacklist;

    #endregion

    #region Prototypes

    [DataField]
    public EntProtoId CollisionResultPrototype = "Ash";

    [DataField]
    public ProtoId<SupermatterDelaminationPrototype>? ForcedDelamination;

    [DataField]
    public ProtoId<SupermatterDelaminationPrototype> DefaultDelamination = "ExplosionSupermatterDelamination";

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

    #endregion

    #region Processing

    /// <summary>
    /// The current preferred delamination
    /// </summary>
    /// <remarks>
    /// Updated every atmos device update
    /// </remarks>
    [DataField, ViewVariables]
    public ProtoId<SupermatterDelaminationPrototype>? PreferredDelamination;

    [DataField]
    public float DamageArchived;

    /// <summary>
    /// Takes the energy that supermatter collision generates and slowly turns it into actual power
    /// </summary>
    [DataField]
    public float MatterPower;

    /// <summary>
    /// The percentage of the gas on the supermatter's tile that is absorbed and evaluated each atmos tick. The absorbed gasses are stored in <see cref="GasStorage"/> until the next atmos tick.
    /// </summary>
    /// <remarks>
    /// Waste gasses are added to the evaluated gas mixture, and the new mixture is released after processing.
    /// </remarks>
    [DataField]
    public float GasEfficiency = 0.15f;

    /// <summary>
    /// Uses <see cref="PowerlossDynamicScaling"/> and <see cref="GasStorage"/> to lessen the effects of our powerloss functions
    /// </summary>
    [DataField, ViewVariables]
    public float PowerlossInhibitor = 1;

    /// <summary>
    /// Based on CO2 percentage, this slowly moves between 0 and 1.
    /// We use it to calculate <see cref="PowerlossInhibitor"/>.
    /// </summary>
    [DataField, ViewVariables]
    public float PowerlossDynamicScaling;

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

    #endregion

    #region Damage

    /// <summary>
    /// Supermatter Damage is multiplied by this value.
    /// </summary> // why does this exist
    [DataField]
    public float DamageMultiplier = 0.25f;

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
    [DataField]
    public bool HasBeenPowered;

    #endregion
}

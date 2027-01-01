using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared._Impstation.Supermatter.Systems;
using Content.Shared.Atmos;
using Content.Shared.Radio;
using Content.Shared.Whitelist;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared._Impstation.Supermatter.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState, AutoGenerateComponentPause, Access(typeof(SharedSupermatterSystem))]
public sealed partial class SupermatterComponent : Component
{
    #region Base

    /// <summary>
    /// The current status of the supermatter, used for alert sounds and the monitoring console
    /// </summary>
    [ViewVariables]
    public SupermatterStatusType Status = SupermatterStatusType.Inactive;

    #endregion

    #region Atmos

    /// <summary>
    /// The percentage of the gas on the supermatter's tile that is absorbed and evaluated each atmos tick. The absorbed gasses are stored in <see cref="GasStorage"/> until the next atmos tick.
    /// </summary>
    /// <remarks>
    /// Waste gasses are added to the evaluated gas mixture, and the new mixture is released after processing.
    /// </remarks>
    [DataField]
    public float GasEfficiency = 0.15f;

    /// <summary>
    /// The supermatter's internal gas storage
    /// </summary>
    [ViewVariables]
    public GasMixture GasStorage = GasMixture.SpaceGas;

    #endregion

    #region Power

    /// <summary>
    /// Used for logging if the supermatter has been powered
    /// </summary>
    [ViewVariables]
    public bool HasBeenPowered;

    /// <summary>
    /// Takes the energy that supermatter collision generates and slowly turns it into actual power
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public float MatterPower;

    /// <summary>
    /// Based on CO2 percentage, this slowly moves between 0 and 1.
    /// We use it to calculate <see cref="PowerDecayInhibitor"/>.
    /// </summary>
    [ViewVariables]
    public float PowerDecayDynamicScaling;

    /// <summary>
    /// Uses <see cref="PowerDecayDynamicScaling"/> and <see cref="GasStorage"/> to lessen the effects of power decay
    /// </summary>
    [ViewVariables]
    public float PowerDecayInhibitor;

    #endregion

    #region Radiation

    /// <summary>
    /// The base number of rads produced by the crystal.
    /// </summary>
    [DataField]
    public float RadiationBase = 4.0f;

    /// <summary>
    /// The multiplier used to scale the bonus rads produced by the supermatter.
    /// </summary>
    [DataField]
    public float RadiationPowerScaling = 1.0f;

    #endregion

    #region Collision

    [DataField]
    public EntityWhitelist? CollisionBlacklist;

    [DataField]
    public EntProtoId CollisionResultPrototype = "Ash";

    #endregion

    #region Delamination

    /// <summary>
    /// Delaminations that the supermatter can have occur, priority based on whichever is listed first
    /// </summary>
    [DataField]
    public List<ProtoId<SupermatterDelaminationPrototype>> EnabledDelaminations = new();

    [DataField]
    public bool Destabilizable;

    [DataField, AutoNetworkedField]
    public ProtoId<SupermatterDelaminationPrototype>? ForcedDelamination;

    [DataField]
    public ProtoId<SupermatterDelaminationPrototype> DefaultDelamination = "ExplosionSupermatterDelamination";

    /// <summary>
    /// How long it takes in seconds for the supermatter to delaminate after reaching zero integrity
    /// </summary>
    [DataField]
    public TimeSpan DelaminationDelay = TimeSpan.FromSeconds(30);

    /// <summary>
    /// The current preferred delamination
    /// </summary>
    [ViewVariables]
    public ProtoId<SupermatterDelaminationPrototype>? PreferredDelamination;

    /// <summary>
    /// Time when the delamination will occur
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan? DelaminationTime;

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
    /// Time between announcements
    /// </summary>
    [DataField]
    public TimeSpan AnnouncementDelay = TimeSpan.FromSeconds(60);

    [ViewVariables]
    public float LastDamage;

    /// <summary>
    /// Time when a announcement will occur
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan AnnouncementTime;

    #endregion

    #region Sound

    [DataField]
    public SoundSpecifier GravityWellSound = new SoundPathSpecifier("/Audio/_Impstation/Supermatter/marauder.ogg");

    [DataField]
    public SoundSpecifier CollisionSound = new SoundPathSpecifier("/Audio/_Impstation/Supermatter/supermatter.ogg");

    [DataField]
    public SoundSpecifier DelaminationSound = new SoundPathSpecifier("/Audio/_Impstation/Supermatter/charge.ogg");

    #endregion
}

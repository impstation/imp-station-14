using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Configuration for the door malice effigy pulse rule.
/// </summary>
[RegisterComponent, Access(typeof(SlasherGameRuleDoorMaliceSystem)), AutoGenerateComponentPause]
public sealed partial class SlasherGameRuleDoorMaliceComponent : Component
{
    /// <summary>Radius (in tiles) around each player to look for doors.</summary>
    [DataField]
    public float DoorRadius = 6f;

    /// <summary>How many non-slasher players to pick as anchors for the pulse.</summary>
    [DataField]
    public int TargetPlayerCount = 3;

    /// <summary>How many doors to select near each chosen player.</summary>
    [DataField]
    public int DoorsPerPlayer = 2;

    /// <summary>Seconds between door toggle pulses.</summary>
    [DataField]
    public float PulseIntervalSeconds = 1f;

    /// <summary>Doors to check when the event closes any doors it left open.</summary>
    [DataField]
    public HashSet<EntityUid> AffectedDoors = new();

    /// <summary>Players whose current positions determine where each pulse looks for doors.</summary>
    [DataField]
    public HashSet<EntityUid> TargetPlayers = new();

    /// <summary>Station selected at startup and used for every tick of this pulse.</summary>
    [DataField]
    public EntityUid? TargetStation;

    /// <summary>Game time of the next door pulse.</summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextPulseAt;
}

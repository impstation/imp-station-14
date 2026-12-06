using Content.Server.QB.Slasher;
using Robust.Shared.Serialization.TypeSerializers.Implementations;
using Robust.Shared.Utility;

namespace Content.Server.QB.GameTicking.Rules.Components;

/// <summary>
/// Server-only Slasher rule state. This component is not networked.
/// </summary>
[RegisterComponent, Access(typeof(SlasherRuleSystem), typeof(SlasherEffigySystem), typeof(SlasherMeatHookSystem), typeof(SlasherDeathTeleportSystem), typeof(SlasherVictorySystem))]
public sealed partial class SlasherRuleComponent : Component
{
    /// <summary>
    /// Shuttle map used to spawn each slasher's private spawn area.
    /// </summary>
    [DataField("spawnShuttlePath", customTypeSerializer: typeof(ResPathSerializer)), ViewVariables(VVAccess.ReadWrite)]
    public ResPath SpawnShuttlePath { get; set; } = new("/Maps/Nonstations/slasher.yml");

    /// <summary>
    /// Current active effigy entity, if one exists.
    /// </summary>
    [DataField]
    public EntityUid? ActiveEffigy { get; set; }

    /// <summary>
    /// Tracks whether any slasher has placed an effigy this round.
    /// </summary>
    [DataField]
    public bool EffigyPlacedEver { get; set; }

    /// <summary>
    /// Tracks whether the crew has destroyed the active effigy.
    /// </summary>
    [DataField]
    public bool EffigyDestroyed { get; set; }

    /// <summary>
    /// Number of soul fragments inserted into the effigy so far.
    /// </summary>
    [DataField]
    public int FragmentInsertions { get; set; }

    /// <summary>
    /// Required fragment count for the current round.
    /// </summary>
    [DataField]
    public int TargetInsertions { get; set; }

    /// <summary>
    /// Set once the rule has triggered evacuation due to effigy failure conditions.
    /// </summary>
    [DataField]
    public bool EvacTriggered { get; set; }

    /// <summary>Total meathooks placed by all Slashers this round.</summary>
    [DataField]
    public int MeathookCount { get; set; }

    /// <summary>Set once the effigy is fully fed; prevents duplicate victory sequences and guards the death-shuttle path.</summary>
    [DataField]
    public bool VictoryTriggered { get; set; }

    /// <summary>
    /// Captured round-end outcome used for Slasher major/minor EOR messaging.
    /// </summary>
    [DataField]
    public SlasherRoundEndOutcome RoundEndOutcome { get; set; } = SlasherRoundEndOutcome.Unset;

    /// <summary>
    /// Set once the round enters the final two-fragments phase.
    /// Prevents repeatedly applying medium/alert-side effects on every insertion.
    /// </summary>
    [DataField]
    public bool FinalPhaseTriggered { get; set; }

}

/// <summary>
/// Round-end result categories used for Slasher EOR summary text.
/// </summary>
public enum SlasherRoundEndOutcome : byte
{
    Unset,
    SlasherMajor,
    CrewMinor,
    CrewMajor,
}

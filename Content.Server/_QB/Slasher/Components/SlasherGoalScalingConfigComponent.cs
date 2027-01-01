using Content.Shared.Destructible.Thresholds;

namespace Content.Server.QB.Slasher.Components;

/// <summary>
/// Configuration for scaling Slasher fragment goals by connected player count.
/// </summary>
[RegisterComponent, Access(typeof(Content.Server.QB.GameTicking.Rules.SlasherRuleSystem))]
public sealed partial class SlasherGoalScalingConfigComponent : Component
{
    /// <summary>
    /// Fragment goals at the low and high ends of the player-count range.
    /// </summary>
    [DataField]
    public MinMax Insertions = new(6, 10);

    /// <summary>
    /// Player counts between which the fragment goal scales.
    /// </summary>
    [DataField]
    public MinMax PlayersForGoal = new(15, 40);
}

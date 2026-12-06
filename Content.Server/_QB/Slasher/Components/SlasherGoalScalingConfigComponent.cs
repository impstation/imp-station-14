namespace Content.Server.QB.Slasher.Components;

/// <summary>
/// Configuration for scaling Slasher fragment goals by connected player count.
/// </summary>
[RegisterComponent, Access(typeof(Content.Server.QB.GameTicking.Rules.SlasherRuleSystem))]
public sealed partial class SlasherGoalScalingConfigComponent : Component
{
    /// <summary>
    /// Minimum fragment goal when scaling by player count.
    /// </summary>
    [DataField]
    public int MinInsertions = 6;

    /// <summary>
    /// Maximum fragment goal when scaling by player count.
    /// </summary>
    [DataField]
    public int MaxInsertions = 10;

    /// <summary>
    /// Minimum player count used for target-insertion scaling.
    /// </summary>
    [DataField]
    public int MinPlayersForGoal = 15;

    /// <summary>
    /// Maximum player count used for target-insertion scaling.
    /// </summary>
    [DataField]
    public int MaxPlayersForGoal = 40;
}

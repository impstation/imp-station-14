namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Configuration for a ghost Boo pulse rule.
/// </summary>
[RegisterComponent, Access(typeof(GhostBooRule))]
public sealed partial class GhostBooRuleComponent : Component
{
    /// <summary>Whether light fixtures can be selected for the boo.</summary>
    [DataField]
    public bool IncludeLights = true;

    /// <summary>Whether speakers can be selected for the boo.</summary>
    [DataField]
    public bool IncludeSpeakers = true;

    /// <summary>Lower bound of the target count before limiting it to available fixtures.</summary>
    [DataField]
    public int MinTargets = 10;

    /// <summary>Upper bound of the target count rolled for each pulse.</summary>
    [DataField]
    public int MaxTargets = 40;
}

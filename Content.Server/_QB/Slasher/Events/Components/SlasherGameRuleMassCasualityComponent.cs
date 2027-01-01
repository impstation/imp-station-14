using Content.Shared.Destructible.Thresholds;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Configuration for the phantom mass casualty crew monitor effigy pulse rule.
/// </summary>
[RegisterComponent, Access(typeof(SlasherGameRuleMassCasualitySystem))]
public sealed partial class SlasherGameRuleMassCasualityComponent : Component
{
    /// <summary>Number of fake sensor entries to generate per pulse.</summary>
    [DataField]
    public MinMax Entries = new(10, 15);

    /// <summary>How long to keep refreshing the fake readings, in seconds.</summary>
    [DataField]
    public float DurationSeconds = 60f;

    /// <summary>Relative weight for a dead reading.</summary>
    [DataField]
    public int DeadWeight = 3;

    /// <summary>Relative weight for a critical reading.</summary>
    [DataField]
    public int CritWeight = 4;

    /// <summary>Relative weight for an injured reading below the critical threshold.</summary>
    [DataField]
    public int BadWeight = 5;
}

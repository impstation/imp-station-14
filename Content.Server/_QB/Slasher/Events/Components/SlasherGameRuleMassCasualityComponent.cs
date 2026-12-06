namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Configuration for the phantom mass casualty crew monitor effigy pulse rule.
/// </summary>
[RegisterComponent, Access(typeof(SlasherGameRuleMassCasualitySystem))]
public sealed partial class SlasherGameRuleMassCasualityComponent : Component
{
    [DataField]
    public int MinEntries = 10;

    [DataField]
    public int MaxEntries = 15;

    [DataField]
    public float DurationSeconds = 60f;

    [DataField]
    public int DeadWeight = 3;

    [DataField]
    public int CritWeight = 4;

    [DataField]
    public int BadWeight = 5;
}

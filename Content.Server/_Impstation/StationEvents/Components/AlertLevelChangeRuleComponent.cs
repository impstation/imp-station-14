namespace Content.Server._Impstation.StationEvents.Components;

/// <summary>
/// Used for easy delayed alert level changes
/// </summary>
[RegisterComponent]
public sealed partial class AlertLevelChangeRuleComponent : Component
{
    [DataField(required: true)]
    public string AlertLevel;

    [DataField]
    public bool PlaySound = true;

    [DataField]
    public bool Announce = true;

    [DataField]
    public bool Force;

    [DataField]
    public bool Locked;
}

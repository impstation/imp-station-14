namespace Content.Server._Impstation.StationEvents.Components;

/// <summary>
/// This is used to change strange moods.
/// </summary>
[RegisterComponent]
public sealed partial class StrangeMoodsUpsetRuleComponent : Component
{
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public bool NewSharedMoods;
}

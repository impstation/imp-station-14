namespace Content.Server._Impstation.StationEvents.Components;

/// <summary>
/// This is used to configure the blinking lights game rule.
/// </summary>
[RegisterComponent]
public sealed partial class BlinkingLightsRuleComponent : Component
{
    [DataField]
    public float LightBlinkChance = 0.33f;

    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<EntityUid, bool> AffectedLights = new();
}

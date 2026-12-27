namespace Content.Shared._Impstation.StagedThreshold.Components;

public abstract partial class BaseXOnStagedThresholdComponent : Component
{
    [DataField, AutoNetworkedField]
    public HashSet<string> KeysIn = new() { StagedThresholdSystem.DefaultThresholdKey };
}

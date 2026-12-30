using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class LightColorOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField(required: true), AutoNetworkedField]
    public Color StartGradient;

    [DataField(required: true), AutoNetworkedField]
    public Color EndGradient;
}

using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class AmbientVolumeOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField(required: true), AutoNetworkedField]
    public float MinVolume;

    [DataField(required: true), AutoNetworkedField]
    public float MaxVolume;

    [DataField, AutoNetworkedField]
    public float Divisor = 1f;

    [DataField, AutoNetworkedField]
    public float Subtractor;
}

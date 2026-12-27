using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class AmbientVolumeOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField(required: true)]
    public float MinVolume;

    [DataField(required: true)]
    public float MaxVolume;

    [DataField]
    public float Divisor = 1f;

    [DataField]
    public float Subtractor;
}

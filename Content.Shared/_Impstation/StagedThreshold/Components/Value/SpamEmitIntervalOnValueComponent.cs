using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SpamEmitIntervalOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField(required: true), AutoNetworkedField]
    public TimeSpan StartMin;

    [DataField(required: true), AutoNetworkedField]
    public TimeSpan StartMax;

    [DataField(required: true), AutoNetworkedField]
    public TimeSpan EndMin;

    [DataField(required: true), AutoNetworkedField]
    public TimeSpan EndMax;

    [DataField, AutoNetworkedField]
    public float MaxValue = 1f;
}

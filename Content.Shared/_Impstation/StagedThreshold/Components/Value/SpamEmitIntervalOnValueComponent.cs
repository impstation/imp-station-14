using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SpamEmitIntervalOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField(required: true), AutoNetworkedField]
    public TimeSpan StartMinInterval;

    [DataField(required: true), AutoNetworkedField]
    public TimeSpan StartMaxInterval;

    [DataField(required: true), AutoNetworkedField]
    public TimeSpan EndMinInterval;

    [DataField(required: true), AutoNetworkedField]
    public TimeSpan EndMaxInterval;

    [DataField, AutoNetworkedField]
    public float MaxValue = 1f;
}

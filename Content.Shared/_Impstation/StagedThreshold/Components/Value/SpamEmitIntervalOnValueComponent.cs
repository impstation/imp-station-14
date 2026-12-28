using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SpamEmitIntervalOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField(required: true), AutoNetworkedField]
    public float MinScalar;

    [DataField(required: true), AutoNetworkedField]
    public float MaxScalar;

    [DataField, AutoNetworkedField]
    public float Divisor = 1f;

    [DataField, AutoNetworkedField]
    public TimeSpan BaseMin = TimeSpan.FromSeconds(1);

    [DataField, AutoNetworkedField]
    public TimeSpan BaseMax = TimeSpan.FromSeconds(1);
}

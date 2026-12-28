using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class LightValuesOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField(required: true), AutoNetworkedField]
    public float MinScalar;

    [DataField(required: true), AutoNetworkedField]
    public float MaxScalar;

    [DataField, AutoNetworkedField]
    public float Divisor = 1f;

    [DataField, AutoNetworkedField]
    public float BaseEnergy = 1f;

    [DataField, AutoNetworkedField]
    public float BaseRadius = 1f;
}

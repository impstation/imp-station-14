using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class LightValuesOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField(required: true), AutoNetworkedField]
    public float StartEnergy;

    [DataField(required: true), AutoNetworkedField]
    public float EndEnergy;

    [DataField(required: true), AutoNetworkedField]
    public float StartRadius;

    [DataField(required: true), AutoNetworkedField]
    public float EndRadius;

    [DataField, AutoNetworkedField]
    public float MaxValue = 1f;
}

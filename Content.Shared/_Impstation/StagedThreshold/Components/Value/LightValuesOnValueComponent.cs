using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.StagedThreshold.Components.Value;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class LightValuesOnValueComponent : BaseXOnStagedThresholdComponent
{
    [DataField]
    public float BaseValue;

    [DataField(required: true)]
    public float MinScalar;

    [DataField(required: true)]
    public float MaxScalar;

    [DataField]
    public float Divisor = 1f;

    [DataField]
    public float EnergyScalar = 1f;

    [DataField]
    public float RadiusScalar = 1f;
}

using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState, Access(typeof(StagedThresholdSystem))]
public sealed partial class StagedThresholdComponent : Component
{
    [DataField(required: true)]
    public Dictionary<string, StagedThresholdData> StagedThresholds = new();

    [DataField, AutoNetworkedField]
    public Dictionary<string, ProtoId<StagedThresholdPrototype>> CurrentThresholds = new();

    [DataField, AutoNetworkedField]
    public Dictionary<string, float> CurrentValues = new();
}

[DataDefinition]
public partial record struct StagedThresholdData
{
    [DataField(required: true)]
    public SortedDictionary<float, ProtoId<StagedThresholdPrototype>> Thresholds = new();

    [DataField]
    public float? MinValue;

    [DataField]
    public float? MaxValue;
}

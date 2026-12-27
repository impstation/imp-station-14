using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class StagedThresholdComponent : Component
{
    [DataField(required: true)]
    public Dictionary<string, SortedDictionary<float, ProtoId<StagedThresholdPrototype>>> StagedThresholds = new();

    [DataField, AutoNetworkedField]
    public Dictionary<string, ProtoId<StagedThresholdPrototype>> CurrentStagedThresholds = new();

    [DataField, AutoNetworkedField]
    public Dictionary<string, float> CurrentValues = new();
}

using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

public abstract partial class BaseXThresholdComponent : Component
{
    [DataField, AutoNetworkedField]
    public string? KeyOut = "threshold"; // have this default val be a static readonly somewhere

    [DataField(required: true)]
    public SortedDictionary<float, ProtoId<StagedThresholdPrototype>> StagedThresholds = new();

    [DataField, AutoNetworkedField]
    public ProtoId<StagedThresholdPrototype> CurrentStagedThreshold;

    [DataField, AutoNetworkedField]
    public float CurrentValue;
}

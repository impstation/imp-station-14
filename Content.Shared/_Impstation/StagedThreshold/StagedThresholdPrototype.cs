using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

[Prototype]
public sealed partial class StagedThresholdPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;
}

using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

[ByRefEvent]
public readonly record struct StagedThresholdChangedEvent<T>(ProtoId<StagedThresholdPrototype> OldStagedThreshold) where T : BaseStagedThresholdComponent;

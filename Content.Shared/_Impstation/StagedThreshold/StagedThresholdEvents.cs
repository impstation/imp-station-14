using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

[ByRefEvent]
public readonly record struct StagedThresholdValueChangedEvent(float OldValue, float NewValue, string Key);

[ByRefEvent]
public readonly record struct StagedThresholdChangedEvent(ProtoId<StagedThresholdPrototype>? OldThreshold, ProtoId<StagedThresholdPrototype>? NewThreshold, string Key);

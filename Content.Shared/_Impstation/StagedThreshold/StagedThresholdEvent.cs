using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

[ByRefEvent]
public readonly record struct CurrentValueChangedEvent(float NewValue, float OldValue, string Key);

[ByRefEvent]
public readonly record struct CurrentThresholdChangedEvent(ProtoId<StagedThresholdPrototype>? NewThreshold, ProtoId<StagedThresholdPrototype>? OldThreshold, string Key);

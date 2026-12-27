using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

[ByRefEvent]
public readonly record struct CurrentValueChangedEvent(float Value, string? Key = null);

[ByRefEvent]
public readonly record struct StagedThresholdChangedEvent(ProtoId<StagedThresholdPrototype> NewThreshold, ProtoId<StagedThresholdPrototype> OldThreshold, string? Key = null);

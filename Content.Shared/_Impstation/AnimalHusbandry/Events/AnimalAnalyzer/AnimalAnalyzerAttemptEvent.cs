

using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.AnimalHusbandry.Events.AnimalAnalyzer;

[ByRefEvent]
public struct AnimalAnalyzerAttemptEvent(EntityUid user)
{
    public EntityUid User { get; } = user;
    public EntityUid? Target;
    public EntProtoId? TargetProto;
    public bool Handled;
}

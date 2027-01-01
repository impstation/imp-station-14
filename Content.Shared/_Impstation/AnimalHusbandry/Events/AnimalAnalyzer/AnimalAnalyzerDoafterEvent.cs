using Content.Shared.DoAfter;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.AnimalHusbandry.Events.AnimalAnalyzer;

[Serializable, NetSerializable]
public sealed partial class AnimalAnalyzerDoafterEvent : SimpleDoAfterEvent;

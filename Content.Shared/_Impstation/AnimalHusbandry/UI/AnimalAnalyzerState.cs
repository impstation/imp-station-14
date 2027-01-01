using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.AnimalHusbandry.UI;

[Serializable, NetSerializable]
public sealed class AnimalAnalyzerState : BoundUserInterfaceState
{
    public NetEntity Target;

    public EntProtoId? TargetProto;

    public NetEntity? User;
}

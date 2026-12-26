using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared.GameTicking.Components;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.Supermatter.Components;

[RegisterComponent, NetworkedComponent]
public sealed partial class SupermatterDestabilizerComponent : Component
{
    [DataField(required: true)]
    public ProtoId<SupermatterDelaminationPrototype> Delamination;

    [DataField]
    public List<EntProtoId<GameRuleComponent>> AddedGameRules = new();

    [DataField]
    public float MaxPercentDamage;

    [DataField]
    public TimeSpan RequiredTime = TimeSpan.FromSeconds(30);
}

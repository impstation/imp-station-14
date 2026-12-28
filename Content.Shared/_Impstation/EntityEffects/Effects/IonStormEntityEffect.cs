using Content.Shared.EntityEffects;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.EntityEffects.Effects;

public sealed partial class IonStorm : EntityEffectBase<IonStorm>
{
    [DataField]
    public bool AffectAI;

    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
        => Loc.GetString("entity-effect-guidebook-ion-storm", ("chance", Probability));
}

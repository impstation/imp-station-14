using Content.Server.StationEvents.Events;
using Content.Shared._Impstation.EntityEffects.Effects;
using Content.Shared.EntityEffects;
using Content.Shared.Silicons.Laws.Components;

namespace Content.Server._Impstation.EntityEffects.Effects;

public sealed class IonStormEffectSystem : EntityEffectSystem<SiliconLawBoundComponent, IonStorm>
{
    protected override void Effect(Entity<SiliconLawBoundComponent> entity, ref EntityEffectEvent<IonStorm> args)
    {
        if (!args.Effect.AffectAI && !HasComp<IonStormTargetComponent>(entity))
            return;

        var ev = new IonStormEvent();
        RaiseLocalEvent(entity, ref ev);
    }
}

using Content.Server.StationEvents.Events;
using Content.Shared.EntityEffects;
using Content.Shared.Silicons.Laws.Components;
using Content.Shared._Impstation.EntityEffects.Effects.Silicon;

namespace Content.Server._Impstation.EntityEffects.Effects.Silicon;

public sealed class IonStormEffectSystem : EntityEffectSystem<SiliconLawBoundComponent, IonStorm>
{
    // by default, the AI is not going to be affected by this. during a delam,
    protected override void Effect(Entity<SiliconLawBoundComponent> entity, ref EntityEffectEvent<IonStorm> args)
    {
        if (!args.Effect.AffectAI)
        {
            if (!HasComp<IonStormTargetComponent>(entity))
                return;
        }

        var ev = new IonStormEvent();
        RaiseLocalEvent(entity, ref ev);
    }
}

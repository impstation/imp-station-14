using Content.Shared._Impstation.Trigger.Components.Triggers;
using Content.Shared.Actions.Events;
using Content.Shared.Trigger;

namespace Content.Shared._Impstation.Trigger.Systems;

public sealed class TriggerOnActionSystem : TriggerOnXSystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TriggerOnActionComponent, ActionPerformedEvent>(OnActionPerformed);
    }

    private void OnActionPerformed(Entity<TriggerOnActionComponent> ent, ref ActionPerformedEvent args)
    {
        Trigger.Trigger(ent, args.Performer, ent.Comp.KeyOut);
    }
}

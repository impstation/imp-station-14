using Content.Shared._Impstation.Trigger.Components.Triggers;
using Content.Shared.Chasm;
using Content.Shared.Trigger;

namespace Content.Shared._Impstation.Trigger.Systems;

public sealed class TriggerOnChasmFallAttemptSystem : TriggerOnXSystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TriggerOnChasmFallAttemptComponent, ChasmFallAttemptEvent>(OnChasmFallAttempt);
    }

    private void OnChasmFallAttempt(Entity<TriggerOnChasmFallAttemptComponent> ent, ref ChasmFallAttemptEvent args)
    {
        Trigger.Trigger(ent, args.Target, ent.Comp.KeyOut);
    }
}

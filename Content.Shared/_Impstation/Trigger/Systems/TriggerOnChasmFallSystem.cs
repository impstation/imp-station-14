using Content.Shared._Impstation.Trigger.Components.Triggers;
using Content.Shared.Chasm;
using Content.Shared.Trigger;

namespace Content.Shared._Impstation.Trigger.Systems;

public sealed class TriggerOnChasmFallSystem : TriggerOnXSystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TriggerOnChasmFallComponent, ChasmFallEvent>(OnChasmFall);
    }

    private void OnChasmFall(Entity<TriggerOnChasmFallComponent> ent, ref ChasmFallEvent args)
    {
        Trigger.Trigger(ent, args.Target, ent.Comp.KeyOut);
    }
}

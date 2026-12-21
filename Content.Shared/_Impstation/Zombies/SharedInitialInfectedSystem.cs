using Content.Shared.Actions;
using Content.Shared.Administration.Systems;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Robust.Shared.Serialization;

namespace Content.Shared.Zombies;

public abstract class SharedInitialInfectedSystem : EntitySystem
{
    [Dependency] private readonly RejuvenateSystem _rejuvenate = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    public void OnUseRevive(Entity<InitialInfectedComponent> ent, ref UnstoppableActionEvent args)
    {
        if (ent.Comp.RemainingRevives <= 0 || !_mobState.IsIncapacitated(ent))
        {
            return;
        }
        ent.Comp.RemainingRevives--;
        _rejuvenate.PerformRejuvenate(ent);
    }
}

public sealed partial class MutationShopActionEvent : InstantActionEvent;

[Serializable, NetSerializable, DataDefinition] public sealed partial class MutateLungeEvent : EntityEventArgs { }
[Serializable, NetSerializable, DataDefinition] public sealed partial class MutateUnstoppableEvent : EntityEventArgs { }

public sealed partial class UnstoppableActionEvent : InstantActionEvent;

using Content.Server._Impstation.Heretic.Ritual;
using Content.Shared._Impstation.Heretic.Components;
using Content.Shared._Impstation.Heretic.Ritual;
using Content.Shared.Heretic.Prototypes;

namespace Content.Server.Heretic.Ritual;

/// <summary>
/// Behavior for rituals which spawn an entity on success.
/// </summary>
public sealed partial class TransmuteBehaviorSystem : SharedRitualBehaviorSystem
{
    [Dependency] private readonly IComponentFactory _factory = default!;

    public override void Initialize()
    {
        base.Initialize();
    }

    public override bool DoRitual(EntityUid performer, EntityUid platform, HereticRitualPrototype ritual)
    {
        // Do nothing!!
        return true;
    }

    public override void DoRitualEffect(EntityUid performer, EntityUid platform, HereticRitualPrototype ritual)
    {
        if (!ritual.Components.TryGetComponent<TransmuteBehaviorComponent>(_factory, out var comp))
            return;

        foreach (var ent in comp.OutputItems.Keys)
        {
            for (var i = 0; i < comp.OutputItems[ent]; i++)
            {
                var spawn = Spawn(ent, Transform(platform).Coordinates);

                // If it's a minion, make the performer the owner.
                if (TryComp<MinionComponent>(spawn, out var minion))
                {
                    minion.BoundOwner = performer;
                }
            }
        }
    }
}

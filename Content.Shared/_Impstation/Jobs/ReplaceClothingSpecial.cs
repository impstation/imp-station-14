using Content.Shared.EntityTable;
using Content.Shared.EntityTable.EntitySelectors;
using Content.Shared.Inventory;
using Content.Shared.Roles;
using Content.Shared.Storage;
using JetBrains.Annotations;
using Robust.Shared.Containers;
using System.Linq;

namespace Content.Shared._Impstation.Jobs;

/// <summary>
/// Replace a character's clothing slot(s) with other clothes and attempt to put the replaced clothing item in their bag.
/// </summary>
[UsedImplicitly]
public sealed partial class ReplaceClothingSpecial : JobSpecial
{
    [DataField]
    public Dictionary<string, EntityTableSelector> Slots = new();

    public override void AfterEquip(EntityUid mob)
    {
        var entMan = IoCManager.Resolve<IEntityManager>();
        var entityTableSystem = entMan.System<EntityTableSystem>();
        var inventorySystem = entMan.System<InventorySystem>();
        var containerSystem = entMan.System<SharedContainerSystem>();

        foreach (var slot in Slots.Keys)
        {
            var spawns =  entityTableSystem.GetSpawns(Slots[slot]).ToList();

            if (!spawns.Any()) // no valid clothes
                return;

            var entity = entMan.SpawnNextToOrDrop(spawns.First(), mob);

            // if the entity is currently wearing something in the slot, take it off and put it in their bag
            if (inventorySystem.TryGetSlotEntity(mob, slot, out var currentClothing))
            {
                if (!inventorySystem.TryGetSlotEntity(mob, "back", out var backpack))
                    return;

                inventorySystem.TryUnequip(mob, slot);

                // the backpack and the entity to be replaced are the same. fuck all life
                if (backpack == currentClothing)
                    return;

                var storageComponent = entMan.GetComponent<StorageComponent>(backpack.Value);
                containerSystem.Insert(currentClothing.Value, storageComponent.Container);
            }

            // put that thing on !!
            if (inventorySystem.TryEquip(mob, entity, slot))
                return;
        }
    }
}

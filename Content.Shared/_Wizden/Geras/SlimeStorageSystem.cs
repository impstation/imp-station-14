using System.Linq;
using Content.Shared.Examine;
using Content.Shared.IdentityManagement;
using Content.Shared.Inventory.VirtualItem;
using Content.Shared.Localizations;
using Content.Shared.Storage;
using Content.Shared._Impstation.Examine; // imp
using Robust.Shared.Utility;

namespace Content.Shared._Wizden.Geras;

/// <summary>
/// Shows items contained in slime storages on examine
/// </summary>
public sealed class SlimeStorageSystem : EntitySystem
{
    [Dependency] private readonly IEntityManager _entityManager = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<SlimeStorageComponent, ExaminedEvent>(OnExamine);
    }

    /// <summary>
    /// Gets contained items and adds them to examine
    /// </summary>
    /// <param name="ent"></param>
    /// <param name="args"></param>
    private void OnExamine(Entity<SlimeStorageComponent> ent, ref ExaminedEvent args)
    {
        if (!TryComp<StorageComponent>(ent, out var storage))
            return;

        var internalItemNames = storage.Container.ContainedEntities
            .Where(entity => !HasComp<VirtualItemComponent>(entity))
            //.Select(item => FormattedMessage.EscapeText(Identity.Name(item, EntityManager))) // imp remove
            // IMP EDIT - accounting for the cases in which entities have unique indefinite articles
            .Select(item => Loc.GetString("comp-hands-examine-wrapper",
                    ("itemName", FormattedMessage.EscapeText(TryComp(item, out PluralNameComponent? plur) ? plur.OverrideName : Identity.Name(item, EntityManager))),
                    ("item", Identity.Entity(item, EntityManager)))
                    )
            // END IMP EDIT
            .ToList();

        if (internalItemNames.Count == 0)
            return;

        var locKey = internalItemNames.Count != 0 ? "slime-examine-internalstorage" : "slime-examine-internalstorage-empty";
        var locUser = ("user", Identity.Entity(ent, EntityManager));
        var locItems = ("items", ContentLocalizationManager.FormatList(internalItemNames));
        using (args.PushGroup(nameof(SlimeStorageComponent)))
        {
            args.PushMarkup(Loc.GetString(locKey, locUser, locItems));
        }
    }
}

using System.Linq;
using Content.Shared.Coordinates;
using Content.Shared.Database;
using Content.Shared.DoAfter;
using Content.Shared.Examine;
using Content.Shared.IdentityManagement;
using Content.Shared.Inventory.VirtualItem;
using Content.Shared.Localizations;
using Content.Shared.Polymorph;
using Content.Shared.Popups;
using Content.Shared.Storage;
using Content.Shared.Storage.EntitySystems;
using Content.Shared.Strip;
using Robust.Shared.Containers;
using Robust.Shared.Utility;

namespace Content.Shared.Geras;

/// <summary>
/// Shows items contained in slime storages on examine
/// </summary>
public sealed class SlimeStorageSystem : EntitySystem
{
    [Dependency] private readonly IEntityManager _entityManager = default!;
    [Dependency] private readonly SharedStorageSystem _storage = default!;
    [Dependency] private readonly SharedContainerSystem _containerSystem = default!;
    [Dependency] private readonly SharedStrippableSystem _strippableSystem = default!;
    [Dependency] private readonly SharedPopupSystem _popupSystem = default!;
    [Dependency] private readonly SharedDoAfterSystem _doAfterSystem = default!;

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
        if (!_entityManager.TryGetComponent<StorageComponent>(ent, out var storage))
            return;
        var internalItemNames = storage.Container.ContainedEntities
            .Where(entity => !HasComp<VirtualItemComponent>(entity))
            .Select(item => FormattedMessage.EscapeText(Identity.Name(item, EntityManager)))
            .Select(itemName => Loc.GetString("comp-hands-examine-wrapper", ("item", itemName)))
            .ToList();

        if (internalItemNames.Count == 0)
            return;

        var locUser = ("user", Identity.Entity(ent, EntityManager));
        var locItems = ("items", ContentLocalizationManager.FormatList(internalItemNames));
        using (args.PushGroup(nameof(SlimeStorageComponent)))
        {
            args.PushMarkup(Loc.GetString("slime-examine-internalstorage", locUser, locItems));
        }
    }
}

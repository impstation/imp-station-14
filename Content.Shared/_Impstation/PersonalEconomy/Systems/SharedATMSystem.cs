using Content.Shared._Impstation.PersonalEconomy.Components;
using Content.Shared._Impstation.PersonalEconomy.Events;
using Content.Shared.Containers.ItemSlots;
using Robust.Shared.Containers;
using Robust.Shared.Network;

namespace Content.Shared._Impstation.PersonalEconomy.Systems;

public sealed class SharedATMSystem : EntitySystem
{
    [Dependency] private readonly INetManager _net = default!;
    [Dependency] private readonly ItemSlotsSystem _itemSlotsSystem = default!;
    [Dependency] private readonly SharedUserInterfaceSystem _interface = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<ATMComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<ATMComponent, EntInsertedIntoContainerMessage>(OnCardInserted);
        SubscribeLocalEvent<ATMComponent, EntRemovedFromContainerMessage>(OnCardRemoved);
    }

    /// <summary>
    ///     Adds the bank card slot to our ATM
    /// </summary>
    /// <param name="entity">Our ATM</param>
    /// <param name="args">The init arguments</param>
    private void OnComponentInit(Entity<ATMComponent> entity, ref ComponentInit args)
    {
        _itemSlotsSystem.AddItemSlot(entity.Owner, ATMComponent.BankCardSlotId, entity.Comp.BankCardSlot);
    }

    /// <summary>
    ///     Called whenever an entity is inserted into an ATM
    /// </summary>
    /// <param name="entity">the ATM</param>
    /// <param name="args">the insertion event</param>
    private void OnCardInserted(Entity<ATMComponent> entity, ref EntInsertedIntoContainerMessage args)
    {
        // If this is the client, ignore this
        if (_net.IsClient)
            return;

        _interface.ServerSendUiMessage(
            entity.Owner,
            ATMUIKey.Key,
            new ATMCardChangeMessage(GetNetEntity(args.Entity))
        );
    }

    /// <summary>
    ///     Called whenever an entity is removed from an ATM
    /// </summary>
    /// <param name="entity">the ATM</param>
    /// <param name="args">the removal event</param>
    private void OnCardRemoved(Entity<ATMComponent> entity, ref EntRemovedFromContainerMessage args)
    {
        // If this is the client, ignore this
        if (_net.IsClient)
            return;

        _interface.ServerSendUiMessage
        (
            entity.Owner,
            ATMUIKey.Key,
            new ATMCardChangeMessage(NetEntity.Invalid)
        );
    }
}

using Content.Shared._Impstation.PersonalEconomy.Systems;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Stacks;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.PersonalEconomy.Components;

/// <summary>
/// This is used to mark things as ATMs.
/// </summary>
[RegisterComponent, NetworkedComponent]
[Access(typeof(SharedATMSystem))]
public sealed partial class ATMComponent : Component
{
    /// <summary>
    ///     The target storage slot we put our bank card into
    /// </summary>
    public static string BankCardSlotId = "bankcard";

    /// <summary>
    ///     The slot that will contain our bank card
    /// </summary>
    [DataField]
    public ItemSlot BankCardSlot = new();

    /// <summary>
    /// The stack representing cash dispensed on withdrawals.
    /// </summary>
    [DataField]
    public ProtoId<StackPrototype> CashType = "Credit";
}

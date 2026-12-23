namespace Content.Shared._Impstation.PersonalEconomy.Components;

/// <summary>
///     This is used to mark things as ATMs.
/// </summary>
[RegisterComponent]
public sealed partial class ATMComponent : Component
{
    /// <summary>
    ///     Slot the bank card goes in.
    /// </summary>
    [DataField]
    public string CardSlotId = "card_slot";
}

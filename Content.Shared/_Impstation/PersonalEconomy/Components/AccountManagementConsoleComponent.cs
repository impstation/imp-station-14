namespace Content.Shared._Impstation.PersonalEconomy.Components;

/// <summary>
///     This is used to mark an entity as an account management console.
/// </summary>
[RegisterComponent]
public sealed partial class AccountManagementConsoleComponent : Component
{
    /// <summary>
    ///     Slot accepting the bank card so that it can be written to.
    /// </summary>
    [DataField]
    public string CardSlotId = "card_slot";
}

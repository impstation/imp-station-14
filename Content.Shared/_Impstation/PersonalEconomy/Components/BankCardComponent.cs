using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.PersonalEconomy.Components;

/// <summary>
/// The component that indicates an entity is a bank card. only keeps track of the account it is connected to.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class BankCardComponent : Component
{
    /// <summary>
    ///     The number used to access this account.
    /// </summary>
    [DataField, AutoNetworkedField]
    public AccountNumber AccountNumber;

    /// <summary>
    ///     The name of the account holder.
    /// </summary>
    [DataField, AutoNetworkedField]
    public string Name = "Unknown";

    /// <summary>
    ///     Localised name for the Bank Card.
    /// </summary>
    [DataField]
    public LocId NamedLocId = "bank-card-name";

    /// <summary>
    ///     Used to decide peoples starting funds.
    ///     This is done by multiplying the base pay by this number.
    /// </summary>
    [DataField]
    public int StartingPaychecks = 3;
}

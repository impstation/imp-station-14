using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.PersonalEconomy.Components;

/// <summary>
/// The component that indicates an entity is a bank card. only keeps track of the account it is connected to.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class BankCardComponent : Component
{

    [DataField, AutoNetworkedField]
    public AccountNumber AccountNumber;

    [DataField, AutoNetworkedField]
    public string Name = "Unknown";

    [DataField]
    public LocId NamedLocId = "bank-card-name";

    // so we take base pay and multiply by this number to get starting bal
    [DataField]
    public int StartingPaychecks = 3;
}

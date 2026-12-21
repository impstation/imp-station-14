using Content.Shared._Impstation.PersonalEconomy.Components;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.PersonalEconomy.Events;

[Serializable, NetSerializable]
public sealed class ATMUseMessage(NetEntity atm) : BoundUserInterfaceMessage
{
    public NetEntity ATM = atm;
}

[Serializable, NetSerializable]
public sealed class ATMCardChangeMessage(NetEntity? bankCard) : BoundUserInterfaceMessage
{
    public NetEntity? BankCard = bankCard;
}

[Serializable, NetSerializable]
public sealed class ATMAttemptWithdrawMessage(NetEntity account, int quantity, bool succeeded = false) : BoundUserInterfaceMessage
{
    public NetEntity? Account = account;
    public int Quantity = quantity;
    public bool Succeeded = succeeded;
}

using Content.Shared._Impstation.PersonalEconomy.Components;
using Content.Shared._Impstation.PersonalEconomy.Events;
using Robust.Shared.Map;
using Robust.Shared.Network;

namespace Content.Shared._Impstation.PersonalEconomy.Systems;

public abstract partial class SharedBankingSystem
{
    private void AttemptWithdrawal(Entity<ATMComponent> entity, ref ATMAttemptWithdrawMessage args)
    {
        if (_netManager.IsClient)
            return;

        var ent = GetEntity(args.Account);
        if (ent == EntityUid.Invalid
            || entity.Comp.BankCardSlot.Item is not { Valid: true } bankCard
            || !TryComp<BankCardComponent>(bankCard, out var bankCardComponent)
            || !int.TryParse((string)$"{bankCardComponent.AccessNumber.Number:000000}", out var i)
            || !TryGetAccount(i, out var accountId)
            || args.Quantity > accountId.Value.Comp.Balance)
        {
            args.Succeeded = false;
            return;
        }

        var cashStack = _prototypeManager.Index(entity.Comp.CashType);
        _stackSystem.SpawnAtPosition(args.Quantity, cashStack, Transform(entity).Coordinates);

        AdjustAccountBalance(bankCardComponent.AccessNumber, args.Quantity*-1);

        AddTransaction((Entity<BankAccountComponent>)accountId, (string)$"{bankCardComponent.AccessNumber.Number:000000}", args.Quantity, TransactionType.Withdrawal);
        args.Succeeded = true;
    }
}

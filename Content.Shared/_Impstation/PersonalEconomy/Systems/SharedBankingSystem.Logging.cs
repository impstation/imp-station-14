using Content.Shared._Impstation.PersonalEconomy.Components;

namespace Content.Shared._Impstation.PersonalEconomy.Systems;

public abstract partial class SharedBankingSystem
{
    /// <summary>
    ///     Adds a transaction to the accounts transaction list.
    ///     This one is specifically for Transfers.
    /// </summary>
    /// <param name="account">The account the log is being added to.</param>
    /// <param name="otherName">The account being transferred to.</param>
    /// <param name="amount">The amount being transferred.</param>
    /// <param name="from">The account being transferred from.</param>
    /// <param name="reason">The reason for the transfer.</param>
    private void AddTransaction(Entity<BankAccountComponent> account, string otherName, int amount, int from, string reason)
    {
        //limit reason length
        if (reason.Length > 64) //todo make this length limit a cvar?
            reason = reason[..64];

        var timestamp = _timing.CurTime.TotalSeconds;
        var transaction = new BankTransaction(from, otherName, amount, timestamp, reason);
        account.Comp.Transactions.Insert(0, transaction);
        if (account.Comp.Transactions.Count > 10) //todo make the history limit a cvar?
            account.Comp.Transactions.RemoveAt(10);

        Dirty(account);
    }

    /// <summary>
    ///     Adds a transaction to the accounts transaction list.
    /// </summary>
    /// <param name="account">The account the log is being added to.</param>
    /// <param name="name">The account doing the transaction.</param>
    /// <param name="amount">The amount involved in the transaction.</param>
    /// <param name="type">The type of transaction.</param>
    private void AddTransaction(Entity<BankAccountComponent> account, string name, int amount, TransactionType type)
    {
        var timestamp = _timing.CurTime.TotalSeconds;
        var transaction = new BankTransaction(name, amount, timestamp, type);
        account.Comp.Transactions.Insert(0, transaction);
        if (account.Comp.Transactions.Count > 10) //todo make the history limit a cvar?
            account.Comp.Transactions.RemoveAt(10);

        Dirty(account);
    }
}

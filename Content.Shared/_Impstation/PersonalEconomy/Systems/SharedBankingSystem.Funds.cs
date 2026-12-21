using Content.Shared._Impstation.PersonalEconomy.Components;

namespace Content.Shared._Impstation.PersonalEconomy.Systems;

public abstract partial class SharedBankingSystem
{
    /// <summary>
    ///     Sets the salary the account will receive.
    /// </summary>
    /// <param name="accessNumber">The Access number of the account.</param>
    /// <param name="salary">The new salary.</param>
    public virtual void SetAccountSalary(AccessNumber accessNumber, int salary)
    {
        if (!TryGetAccount(accessNumber, out var account))
            return;

        account.Value.Comp.Salary = salary;
    }

    /// <summary>
    ///     Sets the accounts balance directly.
    /// </summary>
    /// <param name="accessNumber">The Access number of the account.</param>
    /// <param name="balance">The new balance.</param>
    public virtual void SetAccountBalance(AccessNumber accessNumber, int balance)
    {
        if (!TryGetAccount(accessNumber, out var account))
            return;

        account.Value.Comp.Balance = balance;
        Dirty((Entity<BankAccountComponent>)account);
    }

    /// <summary>
    ///     Adjusts an accounts balance by a set amount.
    /// </summary>
    /// <param name="accessNumber">The Access number of the account.</param>
    /// <param name="amount">The amount the balance will be changed by.</param>
    public virtual void AdjustAccountBalance(AccessNumber accessNumber, int amount)
    {
        if (!TryGetAccount(accessNumber, out var account))
            return;

        account.Value.Comp.Balance += amount;
        Dirty((Entity<BankAccountComponent>)account);
    }
}

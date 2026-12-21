using System.Diagnostics.CodeAnalysis;
using Content.Shared._Impstation.PersonalEconomy.Components;
using Content.Shared._Impstation.PersonalEconomy.Events;
using Content.Shared.Administration;
using Content.Shared.Examine;
using Content.Shared.Interaction;
using Content.Shared.Roles;
using Content.Shared.Stacks;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared._Impstation.PersonalEconomy.Systems;

/// <summary>
/// The main banking system; handles all funds transfers and keeps track of bank accounts etc etc
/// </summary>
public abstract partial class SharedBankingSystem : EntitySystem
{
    [Dependency] private readonly MetaDataSystem _metaData = null!;
    [Dependency] private readonly IGameTiming _timing = null!;
    [Dependency] private readonly IPrototypeManager _prototypeManager = default!;
    [Dependency] private readonly SharedStackSystem _stackSystem = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        SubscribeLocalEvent<BankCardComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<ATMComponent, RequestTransactionMessage>(OnTransactionRequested);
        SubscribeLocalEvent<PosSystemComponent, UpdatePoSSettingsMessage>(OnPoSSettingsUpdate);
        SubscribeLocalEvent<PosSystemComponent, PoSTransactionSucceededMessage>(OnTransactionSucceded);
        SubscribeLocalEvent<PosSystemComponent, PoSTransactionFailedMessage>(OnTransactionFailed);

        Subs.BuiEvents<ATMComponent>(ATMUIKey.Key,
            subs =>
            {
                subs.Event<ATMAttemptWithdrawMessage>(AttemptWithdrawal);
            });
    }

    private void OnTransactionFailed(Entity<PosSystemComponent> ent, ref PoSTransactionFailedMessage args)
    {
        //todo implement this : have the pos system put out a "transaction failed" signal
    }

    private void OnTransactionSucceded(Entity<PosSystemComponent> ent, ref PoSTransactionSucceededMessage args)
    {
        //todo make this put out a "transaction succeded" signal
        TryMakeTransaction(args.Account, ent.Comp.RecipientAccount, ent.Comp.Amount, ent.Comp.Reason);
    }

    private void OnPoSSettingsUpdate(Entity<PosSystemComponent> ent, ref UpdatePoSSettingsMessage args)
    {
        ent.Comp.RecipientAccount = args.Recipient;
        ent.Comp.Amount = args.Amount;
        ent.Comp.Reason = args.Reason;

        Dirty(ent);
    }

    private void OnTransactionRequested(Entity<ATMComponent> ent, ref RequestTransactionMessage args)
    {
        TryMakeTransaction(args.SenderAccount, args.RecipientAccount, args.Amount, args.Reason);
    }

    public bool TryMakeTransaction(AccessNumber sender, TransferNumber recipient, int amount, string reason)
    {
        //todo need to do something for if a transaction becomes invalid after a client confirms it
        if (!VerifyTransaction(sender, recipient, amount))
            return false;

        MakeTransaction(sender, recipient, amount, reason);
        return true;

    }

    private bool VerifyTransaction(AccessNumber sender, TransferNumber recipient, int amount)
    {
        //return false if neither account exists
        if (!TryGetAccount(sender, out var senderAccount) ||
            !TryGetAccountFromTransferNumber(recipient, out var recipientAccount))
            return false;

        //return true if the sender has enough money
        return senderAccount.Value.Comp.Balance >= amount;
    }

    private void MakeTransaction(AccessNumber sender, TransferNumber recipient, int amount, string reason)
    {
        //this should always be true by the time this gets called but
        //could make these out variables from the verify method, maybe?
        //will matter less when I've got a proper cache in buuuuuut
        if (!TryGetAccount(sender, out var senderAccount) || !TryGetAccountFromTransferNumber(recipient, out var recipientAccount))
            return;

        //adjust balances
        senderAccount.Value.Comp.Balance -= amount;
        recipientAccount.Value.Comp.Balance += amount;

        //add transactions!
        AddTransaction(senderAccount.Value, recipientAccount.Value.Comp.Name, -amount, recipient, reason);
        AddTransaction(recipientAccount.Value, senderAccount.Value.Comp.Name, amount, senderAccount.Value.Comp.TransferNumber, reason);
    }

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

    private void OnExamined(Entity<BankCardComponent> ent, ref ExaminedEvent args)
    {
        if (!args.IsInDetailsRange)
            return;

        args.PushMarkup(Loc.GetString("bank-card-examine-access-number", ("number", $"{ent.Comp.AccessNumber.Number:000000}")),4);
        args.PushMarkup(Loc.GetString("bank-card-examine-transfer-number", ("number", $"{ent.Comp.TransferNumber.Number:0000}")),4);

        if (!TryGetAccount(ent.Comp.AccessNumber, out var account))
            return;

        args.PushMarkup("The two below are for testing!", 3);
        args.PushMarkup(Loc.GetString("bank-card-examine-balance", ("balance", account.Value.Comp.Balance)), 2); //todo remove this
        args.PushMarkup(Loc.GetString("bank-card-examine-salary", ("salary", account.Value.Comp.Salary)), 1); //todo remove this
    }

    public bool TryGetAccountFromTransferNumber(TransferNumber transferNumber, [NotNullWhen(true)] out Entity<BankAccountComponent>? account)
    {
        account = null;

        //todo cache this
        var accountQuery = EntityQueryEnumerator<BankAccountComponent>();
        while (accountQuery.MoveNext(out var uid, out var comp))
        {
            if (comp.TransferNumber == transferNumber)
            {
                account = (uid, comp);
                return true;
            }
        }

        return false;
    }

    public bool TryGetAccount(AccessNumber accessNumber, [NotNullWhen(true)] out Entity<BankAccountComponent>? account)
    {
        account = null;

        var accountQuery = EntityQueryEnumerator<BankAccountComponent>();
        while (accountQuery.MoveNext(out var uid, out var comp))
        {
            if (comp.AccessNumber == accessNumber)
            {
                account = (uid, comp);
                return true;
            }
        }

        return false;
    }

    public bool TryGetNetAccount(AccessNumber accessNumber, [NotNullWhen(true)] out NetEntity? accountEnt, [NotNullWhen(true)] out BankAccountComponent? account)
    {
        accountEnt = null;
        account = null;

        var accountQuery = EntityQueryEnumerator<BankAccountComponent>();
        while (accountQuery.MoveNext(out var uid, out var comp))
        {
            if (comp.AccessNumber == accessNumber)
            {
                accountEnt = GetNetEntity(uid);
                account = comp;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Set the name for an account
    /// </summary>
    /// <param name="accessNumber"></param>
    /// <param name="name"></param>
    public virtual void SetAccountName(AccessNumber accessNumber, string name)
    {
        if (!TryGetAccount(accessNumber, out var account))
            return;

        account.Value.Comp.Name = name;
    }

    /// <summary>
    /// Update the details on a bank card to reflect the details of a given account.
    /// </summary>
    /// <param name="card"></param>
    /// <param name="accessNumber"></param>
    public virtual void UpdateCardDetails(Entity<BankCardComponent> card, AccessNumber accessNumber)
    {
        if (!TryGetAccount(accessNumber, out var account))
            return;

        SetCardName(card, account.Value.Comp.Name);
        SetCardNumber(card, account.Value.Comp.AccessNumber);
    }

    /// <summary>
    /// Set the name on a card
    /// </summary>
    /// <param name="card"></param>
    /// <param name="name"></param>
    public virtual void SetCardName(Entity<BankCardComponent> card, string name)
    {
        card.Comp.Name = name;
        _metaData.SetEntityName(card, Loc.GetString(card.Comp.NamedLocId, ("name", name)));
        Dirty(card);
    }

    /// <summary>
    /// set the number on a card
    /// </summary>
    /// <param name="card"></param>
    /// <param name="accessNumber"></param>
    public virtual void SetCardNumber(Entity<BankCardComponent> card, AccessNumber accessNumber)
    {
        card.Comp.AccessNumber = accessNumber;
        Dirty(card);
    }
}

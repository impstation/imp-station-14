using System.Numerics;
using Content.Client._Impstation.PersonalEconomy.UI;
using Content.Client._Impstation.PersonalEconomy.UI.ATM;
using Content.Shared._Impstation.PersonalEconomy.Components;
using Content.Shared._Impstation.PersonalEconomy.Events;
using Robust.Client.UserInterface;

namespace Content.Client._Impstation.PersonalEconomy.BUI;

public sealed class ATMBoundUserInterface : BoundUserInterface
{
    [Dependency] private readonly IEntityManager _entityManager = null!;

    private readonly ClientBankingSystem _banking;

    private ATMMenu? _atmMenu;
    private TransactionMenu? _transactionMenu;
    private MoneyWithdrawMenu? _withdrawMenu;
    private Entity<BankAccountComponent>? _account;
    private Entity<ATMComponent> _self;

    public ATMBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
        _banking = EntMan.System<ClientBankingSystem>();
        if (_entityManager.TryGetComponent<ATMComponent>(owner, out var self))
            _self = (owner, self);
    }

    protected override void Open()
    {
        base.Open();
        IoCManager.InjectDependencies(this);

        _atmMenu = this.CreateWindow<ATMMenu>();
        _atmMenu.OnClose += ClearMenu;

        _atmMenu.OnNumberEntered += s => GetAccountFromString(s);

        _atmMenu.OnClearButtonPressed += ClearMenu;

        _transactionMenu = new TransactionMenu();

        _atmMenu.OnTransactionButtonPressed += _atmMenu.DisplayTransactionMenu;

        _transactionMenu.TransactionConfirmAttempt += () =>
        {
            //todo make this a method yada yada
            if (!VerifyTransaction(_transactionMenu.TransferNumberBox.Text, _transactionMenu.TransferAmount))
            {
                _transactionMenu.ReallyConfirmButton.Disabled = true;
                return;
            }

            _transactionMenu.ReallyConfirmButton.Disabled = false;
        };

        _transactionMenu.TransactionConfirmed += () =>
        {
            //re-verify for safety
            if (!VerifyTransaction(_transactionMenu.TransferNumberBox.Text, _transactionMenu.TransferAmount))
            {
                _transactionMenu.ReallyConfirmButton.Disabled = true;
                return;
            }

            _transactionMenu.ReallyConfirmButton.Disabled = false;

            //not predicted because I'm handling all transaction things server-side
            //might be annoying for some things? I can always move it to shared if it gets *too* annoying to deal with
            SendPredictedMessage(
                new RequestTransactionMessage(
                    _account!.Value.Comp.AccessNumber,
                    int.Parse(_transactionMenu.TransferNumberBox.Text),
                    _transactionMenu.TransferAmount,
                    _transactionMenu.TransferReasonBox.Text)
                );

            //finally, close the menu after a theoretically successful transaction
            //_transactionMenu.Close();
        };

        _atmMenu.Withdraw += AttemptFundsWithdraw;

        GetAccountFromATM();
        _atmMenu.DisplayAccountWindow(_account);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
            return;

        _atmMenu?.Dispose();
        _transactionMenu?.Dispose();
    }

    private void ClearMenu()
    {
        _atmMenu?.CreateInvalidInfoBox();
    }

    //todo move this into banking system
    //actually this kinda can't get moved into there since it needs to convey UI-specific info? maybe have an overload that returns a TransactionFailureReason enum or smth?
    //also want to probably enforce the TransferNumber type restriction here? this only gets called from a place where a transfernumber is guaranteed to be the intention but it feels wierd not doing that
    private bool VerifyTransaction(string recipient, int amount)
    {
        var verified = true;
        //does the recipient exist?
        if (recipient.Length != 4 || //is it a valid transfer number at all
            !int.TryParse(recipient, out var number) ||
            !_banking.TryGetAccountFromTransferNumber(number, out _) //does the recipient exist?
           )
        {
            _transactionMenu!.TransactionRecipientDoesNotExistLabel.Visible = true;
            verified = false;
        }

        //do we have enough money to make the transfer?
        if (_account!.Value.Comp.Balance < amount)
        {
            _transactionMenu!.TransactionNotEnoughFundsLabel.Visible = true;
            verified = false;
        }

        return verified;
    }

    private void GetAccountFromATM()
    {
        if (_self.Owner == EntityUid.Invalid
            || _self.Comp.BankCardSlot.Item is not { Valid: true } bankCard
            || !_entityManager.TryGetComponent<BankCardComponent>(bankCard, out var bankCardComponent))
            return;

        GetAccountFromString($"{bankCardComponent.AccessNumber.Number:000000}");
    }

    private void GetAccountFromString(string account)
    {
        if (!int.TryParse(account, out var i) || !_banking.TryGetNetAccount(i, out var accountId, out var accountComp))
        {
            ClearMenu();
            return;
        }

        var ent = _entityManager.GetEntity(accountId);

        if (ent == null)
            return;

        var realEnt = ((EntityUid)ent, accountComp);
        _atmMenu?.CreateInfoBoxForAccount(realEnt);
        _account = realEnt;
    }

    protected override void ReceiveMessage(BoundUserInterfaceMessage message)
    {
        if (message is not ATMCardChangeMessage cardMessage)
            return;

        if (_atmMenu != null)
        {
            _atmMenu.CheckForCard(cardMessage);
        }

        var ent = _entityManager.GetEntity(message.Entity);

        if (ent == EntityUid.Invalid && _account != null)
            _account = null;
    }

    private void AttemptFundsWithdraw(ATMAttemptWithdrawMessage ev)
    {
        SendMessage(ev);
    }
}

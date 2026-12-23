using Content.Client._Impstation.PersonalEconomy.UI.POS;
using Content.Shared.CCVar;
using Content.Shared._Impstation.PersonalEconomy.Components;
using Content.Shared._Impstation.PersonalEconomy.Events;
using Robust.Client.UserInterface;
using Robust.Shared.Configuration;

namespace Content.Client._Impstation.PersonalEconomy.BUI;

public sealed class PoSBoundUserInterface : BoundUserInterface
{
    private readonly ClientBankingSystem _banking;
    private readonly IConfigurationManager _cfg;
    private PoSMenu? _menu;

    public PoSBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
        _banking = EntMan.System<ClientBankingSystem>();
        _cfg = IoCManager.Resolve<IConfigurationManager>();
    }

    /// <inheritdoc/>
    protected override void Open()
    {
        base.Open();

        var comp = EntMan.GetComponent<PoSSystemComponent>(Owner);

        _menu = this.CreateWindow<PoSMenu>();

        // owner of the pos opens up the locked pin view
        if (IsOwner(comp) || !IsSetUp(comp))
            ShowLockBox();
        else
            ShowCustomerBox();

        _menu.OnClearButtonPressed += () =>
        {
            if (IsSetUp(EntMan.GetComponent<PoSSystemComponent>(Owner)))
                ShowCustomerBox();
        };
    }

    protected override void ReceiveMessage(BoundUserInterfaceMessage message)
    {
        if (message is PosUnlockedMessage)
            ShowSetupBox();
    }

    private static bool IsSetUp(PoSSystemComponent comp)
    {
        return comp.RecipientAccount != 0 && comp.Amount > 0;
    }

    /// <summary>
    ///     Checks if the person interacting is the owner.
    ///     Owner must be holding their card to access the settings view.
    /// </summary>
    /// <param name="comp">The PoS doing the check.</param>
    /// <returns>True if this is the owner.</returns>
    private bool IsOwner(PoSSystemComponent comp)
    {
        return comp.OwnerAccount != 0 && _banking.LocalHoldsAccount(comp.OwnerAccount.Number);
    }

    /// <summary>
    ///     This is what the owner of the keypad sees.
    /// </summary>
    private void ShowLockBox()
    {
        var claimed = EntMan.GetComponent<PoSSystemComponent>(Owner).OwnerAccount != 0;
        _menu!.CreateLockBox(claimed);
        _menu.OnNumberEntered = s =>
        {
            if (int.TryParse(s, out var pin))
                SendPredictedMessage(new UnlockPosMessage(pin));
            //wipe the entry so a wrong PIN doesn't linger for the next attempt
            _menu.ClearKeypad();
        };
    }

    /// <summary>
    ///     This what customers see.
    /// </summary>
    private void ShowCustomerBox()
    {
        var box = _menu!.CreateInvalidPaymentBox();
        box.MerchantPressed += ShowLockBox;
        _menu.OnNumberEntered = OnCustomerAccountEntered;
    }

    /// <summary>
    ///     Converts the inputted account string into an Entity<BankAccountComponent> via the banking system and sends
    ///     it to ShowPaymentBox()
    /// </summary>
    /// <param name="s">The account ID as a string.</param>
    private void OnCustomerAccountEntered(string s)
    {
        var comp = EntMan.GetComponent<PoSSystemComponent>(Owner);
        if (!IsSetUp(comp))
            return;

        if (!int.TryParse(s, out var customerAccount) || !_banking.TryGetAccount(customerAccount, out var account))
        {
            ShowCustomerBox();
            return;
        }

        // the recipient cant pay themselves
        if (comp.RecipientAccount == account.Value.Comp.AccountNumber)
            return;

        ShowPaymentBox(comp, customerAccount);
    }

    /// <summary>
    ///     Shows the box for making a payment to a PoS.
    /// </summary>
    /// <param name="comp">The PoS we're paying.</param>
    /// <param name="customerAccount">The account doing the payment.</param>
    private void ShowPaymentBox(PoSSystemComponent comp, int customerAccount)
    {
        var box = _menu!.CreatePaymentBox();
        //just assume that the bank account will not be null at this point. god help me for when I get around to deleting accounts (:
        //todo make this whole UI account for the fact that these accounts could all get deleted at some point
        _banking.TryGetAccount(comp.RecipientAccount, out var recipient);
        var merchantName = string.IsNullOrWhiteSpace(comp.MerchantName) ? recipient!.Value.Comp.Name : comp.MerchantName;
        var tax = _banking.PosTaxFor(comp);
        var taxPercent = comp.StationLinked ? 0f : _cfg.GetCVar(CCVars.PosTax);
        box.FillOutDetails(merchantName, recipient!.Value.Comp.AccountNumber, comp.Amount, tax, taxPercent, comp.Reason);
        box.TransactionCancelled += Close;

        box.TransactionConfirmed += () =>
        {
            // the customer needs to cover the subtotal plus tax
            var canPay = VerifyTransaction(comp.RecipientAccount, customerAccount, comp.Amount + tax);
            box.NoFundsLabel.Visible = !canPay;
            SendPredictedMessage(new PoSTransactionSuccededMessage());

            if (!canPay)
                return;

            //the sales done, let them tip!!
            _menu!.Visible = false;
            OpenTipMenu(comp.Amount);
        };
    }

    /// <summary>
    ///     Shows the setup box for a PoS.
    ///     This is where they enter their account, charge and reason for transaction.
    /// </summary>
    private void ShowSetupBox()
    {
        var comp = EntMan.GetComponent<PoSSystemComponent>(Owner);
        var box = _menu!.CreateSetupBox();
        _menu.OnNumberEntered = null;

        //prefill from the comp if it's already configured, otherwise seed the recipient with the owner's account
        if (comp.RecipientAccount != 0)
            box.FillOutDetails(comp.RecipientAccount, comp.Amount, comp.Reason, comp.MerchantName);
        else if (comp.OwnerAccount != 0)
            box.TransferNoEntryBox.Text = $"{comp.OwnerAccount.Number:000000}";

        box.TransferNoEntryBox.Editable = !comp.StationLinked;

        box.OnSetupCleared += () =>
        {
            SendPredictedMessage(new UpdatePoSSettingsMessage(0, 0, "", ""));
            ShowLockBox();
        };

        box.OnSetupConfirmed += () =>
        {
            var valid = true;
            //if the recipient doesn't exist, say what's going wrong and mark this as invalid
            if (!VerifyRecipient(box.TransferNoEntryBox.Text, out var number))
            {
                box.InvalidRecipientLabel.Visible = true;
                valid = false;
            }

            //if the transfer amount is 0, say what's going on and mark this as invalid
            if (box.TransferAmount == 0)
            {
                box.InvalidTransferAmountLabel.Visible = true;
                valid = false;
            }

            if (!valid)
            {
                box.SetupConfirmedLabel.Visible = false;
                return;
            }

            box.InvalidRecipientLabel.Visible = false;
            box.InvalidTransferAmountLabel.Visible = false;
            box.SetupConfirmedLabel.Visible = true;

            SendPredictedMessage(new UpdatePoSSettingsMessage(number, box.TransferAmount, box.TransferReasonEntryBox.Text, box.MerchantNameEntryBox.Text));
        };
    }

    /// <summary>
    ///     Opens the menu for people to enter a tip.
    /// </summary>
    /// <param name="subtotal">The pre-tip amount.</param>
    private void OpenTipMenu(int subtotal)
    {
        var tipMenu = this.CreateDisposableControl<TipMenu>();
        tipMenu.OnClose += Close;
        tipMenu.SetSubtotal(subtotal);
        tipMenu.OnTipChosen += amount =>
        {
            if (amount > 0)
                SendPredictedMessage(new PoSTipMessage(amount));
        };
        tipMenu.OpenCentered();
    }

    /// <summary>
    ///     Verifies the recipient of the transation.
    ///     todo these should probably be in a helpers file?
    /// </summary>
    /// <param name="recipient">The alleged recipient.</param>
    /// <param name="recipientNumber">The number of the recipient outputted..</param>
    /// <returns>True if the recipient matches.</returns>
    private bool VerifyRecipient(string recipient, out int recipientNumber)
    {
        recipientNumber = 0;

        if (recipient.Length != 6 || !int.TryParse(recipient, out var number) || !_banking.TryGetAccount(number, out _))
            return false;

        recipientNumber = number;
        return true;
    }

    /// <summary>
    ///     Verifies if the transaction can take place.
    /// </summary>
    /// <param name="recipient">The receiver of the transation.</param>
    /// <param name="sender">The sender of payment.</param>
    /// <param name="amount">The amount paid.</param>
    /// <returns>True if the recipient and sender are legitimate as well as if the sender can afford the transaction.</returns>
    private bool VerifyTransaction(int recipient, int sender, int amount)
    {
        return _banking.TryGetAccount(recipient, out _)
            && _banking.TryGetAccount(sender, out var senderAcc)
            && senderAcc.Value.Comp.Balance >= amount;
    }
}

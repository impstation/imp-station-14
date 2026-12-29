using Content.Client._Impstation.PersonalEconomy.UI;
using Content.Shared._Impstation.PersonalEconomy.Components;
using Content.Shared._Impstation.PersonalEconomy.Events;
using Content.Shared.CCVar;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Stacks;
using Robust.Client.UserInterface;
using Robust.Shared.Configuration;

namespace Content.Client._Impstation.PersonalEconomy.BUI;

public sealed partial class CurrencyExchangeBoundUserInterface : BoundUserInterface
{
    [Dependency] private IConfigurationManager _cfg = default!;

    private readonly ItemSlotsSystem _itemSlots;

    private CurrencyExchangeMenu? _menu;

    public CurrencyExchangeBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
        _itemSlots = EntMan.System<ItemSlotsSystem>();
    }

    /// <inheritdoc/>
    protected override void Open()
    {
        base.Open();

        _menu = this.CreateWindow<CurrencyExchangeMenu>();
        _menu.GetState = GetState;
        _menu.OnInsertPressed += () => SendPredictedMessage(new InsertCashMessage());
        _menu.OnEjectPressed += () => SendPredictedMessage(new EjectCashMessage());
        _menu.OnConvertPressed += () => SendPredictedMessage(new ConvertCurrencyMessage());
    }

    /// <summary>
    ///     Gets the current state of our currency exchange.
    /// </summary>
    /// <returns></returns>
    private (int Count, bool IsScrip, int Tax, int ScripPerSpeso)? GetState()
    {
        if (!EntMan.TryGetComponent<CurrencyExchangeComponent>(Owner, out var exchange))
            return null;

        var cashUid = _itemSlots.GetItemOrNull(Owner, exchange.CashSlotId);
        if (cashUid == null || !EntMan.TryGetComponent<StackComponent>(cashUid, out var stack))
            return null;

        return (stack.Count, stack.StackTypeId == "Scrip", exchange.TaxPercent, _cfg.GetCVar(CCVars.ScripPerSpeso)); // Future note: Change Scrip to Credit if people want Spesos
    }
}

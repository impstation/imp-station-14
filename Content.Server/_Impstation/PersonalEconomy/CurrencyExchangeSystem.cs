using Content.Server.Stack;
using Content.Shared._Impstation.PersonalEconomy.Components;
using Content.Shared._Impstation.PersonalEconomy.Events;
using Content.Shared.CCVar;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Stacks;
using Content.Shared.Station;
using Robust.Shared.Configuration;
using Robust.Shared.Prototypes;

namespace Content.Server._Impstation.PersonalEconomy;

/// <summary>
/// Converts spesos into scrip and vice versa. Meant to be brutal.
/// </summary>
public sealed partial class CurrencyExchangeSystem : EntitySystem
{
    [Dependency] private ItemSlotsSystem _itemSlots = null!;
    [Dependency] private SharedHandsSystem _hands = null!;
    [Dependency] private StackSystem _stack = null!;
    [Dependency] private ServerBankingSystem _banking = null!;
    [Dependency] private SharedStationSystem _station = null!;
    [Dependency] private IConfigurationManager _cfg = default!;

    private static readonly ProtoId<StackPrototype> Spesos = "Credit";
    private static readonly ProtoId<StackPrototype> Scrip = "Scrip"; // Future note: Change Scrip to Credit if people want Spesos

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<CurrencyExchangeComponent, InsertCashMessage>(OnInsertCash);
        SubscribeLocalEvent<CurrencyExchangeComponent, EjectCashMessage>(OnEjectCash);
        SubscribeLocalEvent<CurrencyExchangeComponent, ConvertCurrencyMessage>(OnConvert);
    }

    /// <summary>
    ///     Attempts to insert the inputted currency into the exchange computer.
    /// </summary>
    /// <param name="ent">The exchange computer.</param>
    /// <param name="args">The event carrying the currency.</param>
    private void OnInsertCash(Entity<CurrencyExchangeComponent> ent, ref InsertCashMessage args)
    {
        // grab the first cheese stack in player hands
        foreach (var held in _hands.EnumerateHeld(args.Actor))
        {
            if (!TryComp<StackComponent>(held, out var stack) || !IsCurrency(stack.StackTypeId))
                continue;

            _itemSlots.TryInsert(ent.Owner, ent.Comp.CashSlotId, held, args.Actor);
            break;
        }
    }

    /// <summary>
    ///     Attempts to eject the currency from the computer into the users hands.
    /// </summary>
    /// <param name="ent">The exchange computer.</param>
    /// <param name="args">The event carrying our user.</param>
    private void OnEjectCash(Entity<CurrencyExchangeComponent> ent, ref EjectCashMessage args)
    {
        if (!_itemSlots.TryGetSlot(ent.Owner, ent.Comp.CashSlotId, out var slot))
            return;

        _itemSlots.TryEjectToHands(ent, slot, args.Actor);
    }

    /// <summary>
    ///     Handles converting between Spesos and Scrip as well as taxing the exchange.
    /// </summary>
    /// <param name="ent"></param>
    /// <param name="args"></param>
    private void OnConvert(Entity<CurrencyExchangeComponent> ent, ref ConvertCurrencyMessage args)
    {
        var cashUid = _itemSlots.GetItemOrNull(ent.Owner, ent.Comp.CashSlotId);
        if (cashUid == null || !TryComp<StackComponent>(cashUid, out var stack))
            return;

        if (!TryGetOutput(stack.StackTypeId, out var output))
            return;

        var rate = _cfg.GetCVar(CCVars.ScripPerSpeso);
        if (rate <= 0)
            return;

        // tax skimmed off, rest paid out in the other currency at a set rate
        var inputIsScrip = stack.StackTypeId == Scrip;
        var paid = CurrencyExchangeComponent.ComputeConversion(stack.Count, inputIsScrip, ent.Comp.TaxPercent, rate);
        if (paid <= 0)
            return;

        QueueDel(cashUid.Value);

        // the skimmed tax, in scrip, goes to the stations pool (everything is valued in scrip there)
        var inputScrip = inputIsScrip ? stack.Count : (long) stack.Count * rate;
        var paidScrip = inputIsScrip ? (long) paid * rate : paid;
        DepositTaxToStation(ent, (int) Math.Min(inputScrip - paidScrip, int.MaxValue));

        var result = _stack.SpawnNextToOrDrop(paid, output, ent.Owner);
        _hands.PickupOrDrop(args.Actor, result);
    }

    /// <summary>
    ///     Adds the skimmed tax to the owning stations scrip pool.
    /// </summary>
    /// <param name="exchange">The exchanging computer.</param>
    /// <param name="taxScrip">The taxed Scrip.</param>
    private void DepositTaxToStation(EntityUid exchange, int taxScrip)
    {
        if (taxScrip <= 0)
            return;

        var station = _station.GetOwningStation(exchange);
        if (station == null || !TryComp<StationPayrollComponent>(station, out var payroll))
            return;

        _banking.AdjustBalanceWithLog(payroll.StationAccount, taxScrip, Loc.GetString("nanobank-exchange-tax-name"), Loc.GetString("nanobank-exchange-tax-reason"));
    }

    /// <summary>
    ///     Checks if the given stack is a valid currency.
    /// </summary>
    /// <param name="stackType">The stack we're checking.</param>
    /// <returns>True if the stack is Spesos or Scrip.</returns>
    private bool IsCurrency(ProtoId<StackPrototype> stackType)
    {
        return stackType == Spesos || stackType == Scrip;
    }

    /// <summary>
    ///     Check if the stack is Spesos or Scrip and swaps between them.
    /// </summary>
    /// <param name="input">The inputted currency.</param>
    /// <param name="output">The output currency.</param>
    /// <returns>True if the input is either Spesos or Scrip.</returns>
    private bool TryGetOutput(ProtoId<StackPrototype> input, out ProtoId<StackPrototype> output)
    {
        if (input == Spesos)
        {
            output = Scrip;
            return true;
        }

        if (input == Scrip)
        {
            output = Spesos;
            return true;
        }

        output = default;
        return false;
    }
}

using Content.Server.StationRecords.Systems;
using Content.Shared._Impstation.PersonalEconomy.Components;
using Content.Shared.CriminalRecords;
using Content.Shared.Security;
using Content.Shared.StationRecords;
using Robust.Shared.Timing;

namespace Content.Server._Impstation.PersonalEconomy;

/// <summary>
///     The system handling paying out peoples paycheques.
/// </summary>
public sealed partial class PayrollSystem : EntitySystem
{
    [Dependency] private ServerBankingSystem _banking = null!;
    [Dependency] private IGameTiming _timing = null!;
    [Dependency] private SharedTransformSystem _xform = null!;
    [Dependency] private StationRecordsSystem _records = null!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StationPayrollComponent, ComponentStartup>(OnStartup);
    }

    /// <summary>
    ///     Sets up the account for the station to pay out salaries from.
    ///     Also sets up when the first payout will be.
    /// </summary>
    /// <param name="ent">The station getting a bank account.</param>
    /// <param name="args">The startup event.</param>
    private void OnStartup(Entity<StationPayrollComponent> ent, ref ComponentStartup args)
    {
        if (ent.Comp.AccountCreated)
            return;

        // the station gets its own account to pay salaries out of
        var account = _banking.CreateNewAccount(Loc.GetString("nanobank-station-bank"), ent.Owner);
        account.Comp.IsStationAccount = true;
        Dirty(account);
        ent.Comp.StationAccount = account.Comp.AccountNumber;
        ent.Comp.NextPayout = _timing.CurTime + ent.Comp.PayoutInterval;
        ent.Comp.InitialFundTime = _timing.CurTime + ent.Comp.InitialFundDelay;
        ent.Comp.AccountCreated = true;
        Dirty(ent);
    }

    /// <summary>
    ///     Checks if it's time to pay the workers.
    ///     This loops through all stations capable of doing a payroll, in the event that there's more than one.
    /// </summary>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<StationPayrollComponent>();
        while (query.MoveNext(out var uid, out var payroll))
        {
            if (!payroll.AccountCreated)
                continue;

            if (!payroll.InitialFunded && _timing.CurTime >= payroll.InitialFundTime)
            {
                FundStationPool((uid, payroll));
                payroll.InitialFunded = true;
                Dirty(uid, payroll);
            }

            // only do the full station payout if its been long enough.
            if (_timing.CurTime < payroll.NextPayout)
                continue;

            RunCycle((uid, payroll));
            payroll.NextPayout = _timing.CurTime + payroll.PayoutInterval;
            Dirty(uid, payroll);
        }
    }

    /// <summary>
    ///     Pays into the station itself based on the amount of crew there are that belong to the station.
    ///     Any crew being withheld funding will cause a subtraction.
    /// </summary>
    /// <param name="station">The station being funded.</param>
    private void FundStationPool(Entity<StationPayrollComponent> station)
    {
        if (!_banking.TryGetAccount(station.Comp.StationAccount, out var stationAccount))
            return;

        var eligible = 0;
        var query = EntityQueryEnumerator<BankAccountComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (!BelongsToStation(uid, station.Owner) || comp.AccountNumber == station.Comp.StationAccount)
                continue;
            if (!ShouldWithhold(station.Owner, comp, out _))
                eligible++; // only pay the station for crew that is nice :)
        }

        var funding = station.Comp.BaseFunding + station.Comp.PerCrewFunding * eligible;
        _banking.SetAccountBalance(station.Comp.StationAccount, stationAccount.Value.Comp.Balance + funding);
    }

    /// <summary>
    ///     Runs a payment cycle.
    ///     This function funds the station for the cycle and then pays those who are currently receiving salary.
    /// </summary>
    /// <param name="station">The generous station.</param>
    private void RunCycle(Entity<StationPayrollComponent> station)
    {
        if (!_banking.TryGetAccount(station.Comp.StationAccount, out _))
            return;

        // funds the station for the cycle
        FundStationPool(station);

        // pay everyone!!!
        var query = EntityQueryEnumerator<BankAccountComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (!BelongsToStation(uid, station.Owner) || comp.AccountNumber == station.Comp.StationAccount)
                continue;
            if (comp.Salary <= 0)
                continue;

            if (ShouldWithhold(station.Owner, comp, out var reason))
            {
                _banking.LogWithheld(comp.AccountNumber, reason);
                continue;
            }

            _banking.TryMakeTransaction(station.Comp.StationAccount, comp.AccountNumber, comp.Salary, Loc.GetString("nanobank-salary-reason"));
        }
    }

    /// <summary>
    ///     Handles checking if an account should have its payment withheld.
    ///     Pay is withheld manually or automatically for wanted/detained crew.
    ///     This does not give the HOP legitimate reason to beat inmates to death.
    /// </summary>
    /// <param name="station">The station the account is under.</param>
    /// <param name="comp">The account we're checking.</param>
    /// <param name="reason">The reason the pay is withheld.</param>
    /// <returns>Returns true if the payment is withheld.</returns>
    private bool ShouldWithhold(EntityUid station, BankAccountComponent comp, out string reason)
    {
        if (comp.Status == PaymentStatus.Suspended)
        {
            reason = comp.StatusReason.Length != 0
                ? Loc.GetString("nanobank-withheld-reason", ("reason", comp.StatusReason))
                : Loc.GetString("nanobank-withheld");
            return true;
        }

        if (comp.StationRecordId != 0)
        {
            var key = new StationRecordKey(comp.StationRecordId, station);
            if (_records.TryGetRecord<CriminalRecord>(key, out var crim)
                && crim.Status is SecurityStatus.Wanted or SecurityStatus.Detained)
            {
                var status = Loc.GetString(crim.Status == SecurityStatus.Wanted
                    ? "nanobank-withheld-wanted"
                    : "nanobank-withheld-detained");
                reason = Loc.GetString("nanobank-withheld-reason", ("reason", status));
                return true;
            }
        }

        reason = string.Empty;
        return false;
    }

    /// <summary>
    ///     Checks if an account belongs to the station.
    /// </summary>
    /// <param name="account">The account we're checking.</param>
    /// <param name="station">The station we're checking.</param>
    /// <returns>True if the account belongs.</returns>
    private bool BelongsToStation(EntityUid account, EntityUid station)
    {
        return _xform.GetParentUid(account) == station;
    }
}

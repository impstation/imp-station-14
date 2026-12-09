using Content.Server.Fax;
using Content.Server.GameTicking.Rules;
using Content.Shared.Fax.Components;
using Content.Shared.GameTicking.Components;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Sends a fax printout to command and a randomized subset of additional station fax machines.
/// </summary>
public sealed class FaxSendRule : SlasherPulseGameRuleSystem<FaxSendRuleComponent>
{
    [Dependency] private readonly FaxSystem _fax = default!;

    /// <inheritdoc/>
    protected override void Started(EntityUid uid, FaxSendRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (component.MessageLocaleKeys.Count == 0)
            return;

        if (!TryGetPulseStation(out var chosenStation))
            return;

        var stationFaxes = GetStationFaxes(chosenStation);

        if (stationFaxes.Count == 0)
            return;

        var messageKey = component.MessageLocaleKeys[RobustRandom.Next(component.MessageLocaleKeys.Count)];
        var messageBody = Loc.GetString(messageKey);
        var printout = new FaxPrintout(messageBody, component.PrintoutTitle);

        var selected = SelectTargetFaxes(stationFaxes, component);
        SendPrintouts(selected, printout);
    }

    /// <summary>Collects fax machines on the station selected for this pulse.</summary>
    private List<EntityUid> GetStationFaxes(EntityUid? chosenStation)
    {
        var stationFaxes = new List<EntityUid>();
        var faxQuery = EntityQueryEnumerator<FaxMachineComponent>();
        while (faxQuery.MoveNext(out var faxUid, out _))
        {
            if (!IsOnPulseStation(faxUid, chosenStation))
                continue;

            stationFaxes.Add(faxUid);
        }

        return stationFaxes;
    }

    /// <summary>Includes command faxes and samples additional recipients from the same station.</summary>
    private HashSet<EntityUid> SelectTargetFaxes(List<EntityUid> stationFaxes, FaxSendRuleComponent component)
    {
        var selected = new HashSet<EntityUid>();
        foreach (var faxUid in stationFaxes)
        {
            if (!TryComp<FaxMachineComponent>(faxUid, out var faxComp) || !faxComp.ReceiveNukeCodes)
                continue;

            selected.Add(faxUid);
            break;
        }

        var randomCandidates = new List<EntityUid>();
        foreach (var faxUid in stationFaxes)
        {
            if (selected.Contains(faxUid))
                continue;

            randomCandidates.Add(faxUid);
        }

        RobustRandom.Shuffle(randomCandidates);
        var randomCount = RobustRandom.Next(component.MinRandomFaxes, component.MaxRandomFaxes + 1);
        randomCount = Math.Clamp(randomCount, 0, randomCandidates.Count);

        for (var i = 0; i < randomCount; i++)
            selected.Add(randomCandidates[i]);

        return selected;
    }

    /// <summary>Sends the same printout to each selected fax machine.</summary>
    private void SendPrintouts(HashSet<EntityUid> selected, FaxPrintout printout)
    {
        foreach (var faxUid in selected)
        {
            if (!TryComp<FaxMachineComponent>(faxUid, out var faxComp))
                continue;

            _fax.Receive(faxUid, printout, component: faxComp);
        }
    }
}

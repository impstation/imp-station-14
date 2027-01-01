using Content.Server._Impstation.StationEvents.Components;
using Content.Server.AlertLevel;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;

namespace Content.Server._Impstation.StationEvents.Events;

public sealed class AlertLevelChangeRule : StationEventSystem<AlertLevelChangeRuleComponent>
{
    [Dependency] private readonly AlertLevelSystem _alertLevel = default!;

    protected override void Started(EntityUid uid, AlertLevelChangeRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        if (!TryGetRandomStation(out var station))
        {
            ForceEndSelf(uid, gameRule);
            return;
        }

        base.Started(uid, component, gameRule, args);

        _alertLevel.SetLevel(station.Value, component.AlertLevel, component.PlaySound, component.Announce, component.Force, component.Locked);
    }
}

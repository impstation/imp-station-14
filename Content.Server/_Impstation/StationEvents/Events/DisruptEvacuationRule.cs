using Content.Server._Impstation.StationEvents.Components;
using Content.Server.Announcements.Systems;
using Content.Server.Communications;
using Content.Server.RoundEnd;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;

namespace Content.Server._Impstation.StationEvents.Events;

public sealed class DisruptEvacuationRule : StationEventSystem<DisruptEvacuationRuleComponent>
{
    [Dependency] private readonly AnnouncerSystem _announcer = default!;
    [Dependency] private readonly RoundEndSystem _roundEndSystem = default!;
    private static readonly string ShuttleAnnouncementId = "ShuttleRecalled";

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<CommunicationConsoleCallShuttleAttemptEvent>(OnShuttleCallAttempt);
    }

    protected override void Started(EntityUid uid, DisruptEvacuationRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (!_roundEndSystem.IsRoundEndRequested())
            return;

        _roundEndSystem.CancelRoundEndCountdown(uid, true);
        _announcer.SendAnnouncementMessage(
            _announcer.GetAnnouncementId(ShuttleAnnouncementId),
            component.EvacRecallAnnouncement,
            component.EvacRecallAnnouncementSender,
            component.EvacRecallAnnouncementColor
        );
    }

    private void OnShuttleCallAttempt(ref CommunicationConsoleCallShuttleAttemptEvent ev)
    {
        var query = QueryActiveRules();
        while (query.MoveNext(out _, out var disruptEvacuationRule, out _))
        {
            ev.Cancelled = true;
            ev.Reason = Loc.GetString(disruptEvacuationRule.ConsoleCancelMessage);
            break;
        }
    }
}

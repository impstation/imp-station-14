using Content.Server._Impstation.StationEvents.Components;
using Content.Server.Announcements.Systems;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;
using Robust.Shared.Player;

namespace Content.Server._Impstation.StationEvents.Events;

public sealed class AnnouncementRule : StationEventSystem<AnnouncementRuleComponent>
{
    [Dependency] private readonly AnnouncerSystem _announcer = default!;

    protected override void Started(EntityUid uid, AnnouncementRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        _announcer.SendAnnouncement(
            _announcer.GetAnnouncementId(component.Id),
            Filter.Broadcast(),
            component.Message,
            component.Sender,
            component.Color
        );
    }
}

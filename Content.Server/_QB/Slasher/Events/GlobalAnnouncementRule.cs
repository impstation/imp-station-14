using Content.Server.Chat.Systems;
using Content.Server.GameTicking.Rules;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;
using Robust.Shared.Audio;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Broadcasts a randomized global announcement.
/// </summary>
public sealed class GlobalAnnouncementRule : StationEventSystem<GlobalAnnouncementRuleComponent>
{
    [Dependency] private readonly ChatSystem _chat = default!;

    /// <inheritdoc/>
    protected override void Started(EntityUid uid, GlobalAnnouncementRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (component.AnnouncementLocaleKeys.Count == 0)
            return;

        var localeKey = component.AnnouncementLocaleKeys[RobustRandom.Next(component.AnnouncementLocaleKeys.Count)];
        var message = Loc.GetString(localeKey);
        var sender = Loc.GetString(component.SenderLocaleKey);
        SoundSpecifier? sound = null;
        if (component.AnnouncementSounds.Count > 0)
            sound = component.AnnouncementSounds[RobustRandom.Next(component.AnnouncementSounds.Count)];

        _chat.DispatchGlobalAnnouncement(
            message,
            sender: sender,
            playSound: component.PlaySound,
            announcementSound: sound,
            colorOverride: component.Color);
    }
}

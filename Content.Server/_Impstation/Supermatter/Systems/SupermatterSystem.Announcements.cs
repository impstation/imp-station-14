using Content.Server.Chat.Systems;
using Content.Server.Radio.EntitySystems;
using Content.Shared._Impstation.Supermatter;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.Chat;
using Content.Shared.Speech;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class SupermatterSystem
{
    [Dependency] private readonly ChatSystem _chat = default!;
    [Dependency] private readonly RadioSystem _radio = default!;

    private void Announce(Entity<SupermatterComponent> ent)
    {
        if (ent.Comp.DelaminationTime is { } delaminationTime)
        {
            ent.Comp.AnnouncementTime = GetDelaminationAnnouncementDelay(delaminationTime) + Timing.CurTime;
            AnnounceDelamination(ent, delaminationTime);
            return;
        }

        // We do not need to send any announcements if the supermatter is not damaged.
        if (ent.Comp.Status < SupermatterStatusType.Warning)
            return;

        var damage = StagedThreshold.GetCurrentValue(ent.Owner, SupermatterConstants.DamageKey);
        if (damage < ent.Comp.LastDamage)
            AnnounceHealing(ent);
        else if (damage > ent.Comp.LastDamage)
            AnnounceDamage(ent);
        else
            return;

        ent.Comp.AnnouncementTime = ent.Comp.AnnouncementDelay + Timing.CurTime;
    }

    private TimeSpan GetDelaminationAnnouncementDelay(TimeSpan delamTime)
    {
        var seconds = delamTime.TotalSeconds - Timing.CurTime.TotalSeconds;

        return seconds switch
        {
            > 30 => TimeSpan.FromSeconds(10),
            > 5 => TimeSpan.FromSeconds(5),
            _ => TimeSpan.FromSeconds(1),
        };
    }

    private void AnnounceDelamination(Entity<SupermatterComponent> ent, TimeSpan delaminationTime)
    {
        var seconds = Math.Ceiling(delaminationTime.TotalSeconds - Timing.CurTime.TotalSeconds);
        if (seconds <= 0)
            return;

        var message = seconds switch
        {
            > 60 => Loc.GetString("supermatter-time-before-delam", ("seconds", seconds)),
            > 5 => Loc.GetString("supermatter-seconds-before-delam-countdown", ("seconds", seconds)),
            _ => Loc.GetString("supermatter-seconds-before-delam-imminent", ("seconds", seconds)),
        };

        SendAnnouncement(ent, message, true);
    }

    private void AnnounceHealing(Entity<SupermatterComponent> ent)
    {
        var isEmergency = ent.Comp.Status >= SupermatterStatusType.Emergency;
        var message = Loc.GetString("supermatter-healing", ("integrity", GetIntegrity(ent.AsNullable()).ToString("0.00")));

        SendAnnouncement(ent, message, isEmergency, true);
    }

    private void AnnounceDamage(Entity<SupermatterComponent> ent)
    {
        // We don't want to send the 0% integrity message, and we only want to emit the warning if the supermatter is taking damage. 
        var isEmergency = ent.Comp.Status >= SupermatterStatusType.Emergency;
        var name = Name(ent);
        var message = Loc.GetString(isEmergency ? "supermatter-emergency" : "supermatter-warning",
            ("typeUpper", name.ToUpper()),
            ("type", name),
            ("integrity", GetIntegrity(ent.AsNullable()).ToString("0.00")));

        SendAnnouncement(ent, message, isEmergency);

        if (StagedThreshold.IsLowestThresholdReached(ent.Owner, SupermatterConstants.PowerKey))
            SendAnnouncement(ent, Loc.GetString("supermatter-warning-power"), isEmergency);

        if (ent.Comp.PowerDecayInhibitor >= SupermatterConstants.AnnouncementMinPowerDecayInhibitor)
            SendAnnouncement(ent, Loc.GetString("supermatter-warning-power-decay-inhibitor"), isEmergency);

        if (ent.Comp.GasStorage.TotalMoles >= SupermatterConstants.MolesDamageThreshold)
            SendAnnouncement(ent, Loc.GetString("supermatter-warning-mole"), isEmergency);

        if (PrototypeManager.Resolve(ent.Comp.PreferredDelamination, out var delam) && delam.WarningMessage is { } delamMessage)
            SendAnnouncement(ent, Loc.GetString(delamMessage), isEmergency);
    }

    /// <summary>
    /// Sends the given message to local chat and a radio channel
    /// </summary>
    /// <param name="global">If true, sends the message to the common radio</param>
    private void SendAnnouncement(Entity<SupermatterComponent> ent, string message, bool global = false, bool silent = false)
    {
        if (ent.Comp.SuppressAnnouncements)
            return;

        if (string.IsNullOrEmpty(message))
            return;

        if (silent && TryComp<SpeechComponent>(ent, out var speech))
        {
            var oldSpeechSounds = speech.SpeechSounds;
            speech.SpeechSounds = null;

            _chat.TrySendInGameICMessage(ent, message, InGameICChatType.Speak, false);

            speech.SpeechSounds = oldSpeechSounds;
        }
        else
            _chat.TrySendInGameICMessage(ent, message, InGameICChatType.Speak, false);

        var channel = global ? SharedChatSystem.CommonChannel : ent.Comp.Channel;
        _radio.SendRadioMessage(ent, message, channel, ent);
    }
}

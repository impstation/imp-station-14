using Content.Shared._Impstation.Supermatter;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.Chat;
using Content.Shared.Speech;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class SupermatterSystem
{
    // TODO this needs a good look at
    protected override void OnPeriodicStagedThreshold(Entity<SupermatterComponent> ent)
    {
        if (ent.Comp.SuppressAnnouncements)
            return;

        var damage = StagedThreshold.GetCurrentValue(ent.Owner, SupermatterConstants.DamageKey);

        // We do not need to send any announcements if the supermatter is not damaged.
        if (MathHelper.CloseTo(damage, 0.0f, 0.05f))
            return;

        var integrity = GetIntegrity(ent.AsNullable()).ToString("0.00");
        var isHealing = damage < ent.Comp.DamageArchived;
        var isTakingDamage = damage > ent.Comp.DamageArchived;

        switch (ent.Comp.Status)
        {
            case SupermatterStatusType.Delaminating when ent.Comp.DelaminationTime.HasValue:
                {
                    var seconds = Math.Ceiling(ent.Comp.DelaminationTime.Value.TotalSeconds - Timing.CurTime.TotalSeconds);

                    var message = seconds switch
                    {
                        > 60 => Loc.GetString("supermatter-time-before-delam", ("time", ent.Comp.DelaminationTime.Value - Timing.CurTime)),
                        < 5 => Loc.GetString("supermatter-seconds-before-delam-imminent", ("seconds", seconds)),
                        _ => Loc.GetString("supermatter-seconds-before-delam-countdown", ("seconds", seconds)),
                    };

                    if (seconds < 5 && TryComp<SpeechComponent>(ent, out var speech))
                        speech.SoundCooldownTime = 4.5f;

                    SendSupermatterAnnouncement(ent, message, true);
                    break;
                }

            case >= SupermatterStatusType.Warning when isHealing:
                {
                    var message = Loc.GetString("supermatter-healing", ("integrity", integrity));
                    var global = ent.Comp.Status >= SupermatterStatusType.Emergency;

                    if (TryComp<SpeechComponent>(ent, out var speech))
                        // Reset speech cooldown after healing is started
                        speech.SoundCooldownTime = 0.5f;

                    SendSupermatterAnnouncement(ent, message, global);
                    break;
                }

            case >= SupermatterStatusType.Warning when isTakingDamage:
                {
                    // We don't want to send the 0% integrity message, and we only want to emit the warning if the supermatter is taking damage. 
                    var isEmergency = ent.Comp.Status >= SupermatterStatusType.Emergency;
                    var name = Name(ent);
                    var message = Loc.GetString(isEmergency ? "supermatter-emergency" : "supermatter-warning",
                        ("integrity", integrity),
                        ("typeUpper", name.ToUpper()),
                        ("type", name));
                    SendSupermatterAnnouncement(ent, message, isEmergency);

                    if (StagedThreshold.IsLowestThresholdReached(ent.Owner, SupermatterConstants.PowerKey))
                    {
                        SendSupermatterAnnouncement(ent, Loc.GetString(ent.Comp.PowerlossInhibitor >= 0.5 ? "supermatter-threshold-power" : "supermatter-threshold-powerloss"));
                    }

                    if (ent.Comp.GasStorage.TotalMoles >= SupermatterConstants.MolePenaltyThreshold)
                    {
                        message = Loc.GetString("supermatter-threshold-mole");
                        SendSupermatterAnnouncement(ent, message);
                    }

                    break;
                }
        }
    }

    /// <summary>
    /// Sends the given message to local chat and a radio channel
    /// </summary>
    /// <param name="global">If true, sends the message to the common radio</param>
    private void SendSupermatterAnnouncement(Entity<SupermatterComponent> ent, string message, bool global = false)
    {
        if (ent.Comp.SuppressAnnouncements)
            return;

        if (string.IsNullOrEmpty(message))
            return;

        var channel = global ? SharedChatSystem.CommonChannel : ent.Comp.Channel;

        _chat.TrySendInGameICMessage(ent, message, InGameICChatType.Speak, hideChat: false, checkRadioPrefix: true);
        _radio.SendRadioMessage(ent, message, channel, ent);
    }
}

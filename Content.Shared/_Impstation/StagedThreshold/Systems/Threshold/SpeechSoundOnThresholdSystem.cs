using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Content.Shared.Speech;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class SpeechSoundOnThresholdSystem : BaseXOnThresholdSystem<SpeechSoundOnThresholdComponent>
{
    protected override void OnThresholdChanged(Entity<SpeechSoundOnThresholdComponent> ent, ref StagedThresholdChangedEvent args)
    {
        if (args.NewThreshold is not { } newThreshold)
            return;

        if (!TryComp<SpeechComponent>(ent, out var speech))
            return;

        if (ent.Comp.Sounds.TryGetValue(newThreshold, out var sound))
        {
            speech.SpeechSounds = sound;
            Dirty(ent, speech);
        }

        if (ent.Comp.AudioParams.TryGetValue(newThreshold, out var audioParams))
            speech.AudioParams = audioParams;

        if (ent.Comp.Cooldowns.TryGetValue(newThreshold, out var cooldown))
            speech.SoundCooldownTime = cooldown;
    }
}

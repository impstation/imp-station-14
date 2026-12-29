using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Content.Shared.Speech;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class SpeechSoundsOnThresholdSystem : BaseXOnThresholdSystem<SpeechSoundsOnThresholdComponent>
{
    protected override void OnThresholdChanged(Entity<SpeechSoundsOnThresholdComponent> ent, ref CurrentThresholdChangedEvent args)
    {
        if (args.NewThreshold is not { } newThreshold)
            return;

        if (!ent.Comp.Sounds.TryGetValue(newThreshold, out var sound))
            return;

        if (!TryComp<SpeechComponent>(ent, out var speech))
            return;

        speech.SpeechSounds = sound;
        Dirty(ent, speech);
    }
}

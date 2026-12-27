using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Content.Shared.Speech;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class SpeechSoundsOnThresholdSystem : BaseXOnThresholdSystem<SpeechSoundsOnThresholdComponent>
{
    protected override void OnThresholdChanged(Entity<SpeechSoundsOnThresholdComponent> ent, ref StagedThresholdChangedEvent args)
    {
        if (!TryComp<SpeechComponent>(ent, out var speech))
            return;

        if (!ent.Comp.Sounds.TryGetValue(args.NewThreshold, out var sound))
            return;

        speech.SpeechSounds = sound;
        Dirty(ent, speech);
    }
}

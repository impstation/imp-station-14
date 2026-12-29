using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Content.Shared.Sound.Components;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class SpamEmitSoundOnThresholdSystem : BaseXOnThresholdSystem<SpamEmitSoundOnThresholdComponent>
{
    protected override void OnThresholdChanged(Entity<SpamEmitSoundOnThresholdComponent> ent, ref CurrentThresholdChangedEvent args)
    {
        if (args.NewThreshold is not { } newThreshold)
            return;

        if (!ent.Comp.Sounds.TryGetValue(newThreshold, out var sound))
            return;

        if (!TryComp<SpamEmitSoundComponent>(ent, out var spamEmit))
            return;

        spamEmit.Sound = sound;
        Dirty(ent, spamEmit);
    }
}

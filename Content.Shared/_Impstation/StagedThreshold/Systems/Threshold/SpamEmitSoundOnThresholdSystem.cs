using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Content.Shared.Sound.Components;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class SpamEmitSoundOnThresholdSystem : BaseXOnThresholdSystem<SpamEmitSoundOnThresholdComponent>
{
    protected override void OnThresholdChanged(Entity<SpamEmitSoundOnThresholdComponent> ent, ref StagedThresholdChangedEvent args)
    {
        if (!TryComp<SpamEmitSoundComponent>(ent, out var spamEmit))
            return;

        if (!ent.Comp.Sounds.TryGetValue(args.NewThreshold, out var sound))
            return;

        spamEmit.Sound = sound;
        Dirty(ent, spamEmit);
    }
}

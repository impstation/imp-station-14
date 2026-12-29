using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Content.Shared.Audio;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class AmbientSoundOnThresholdSystem : BaseXOnThresholdSystem<AmbientSoundOnThresholdComponent>
{
    [Dependency] private readonly SharedAmbientSoundSystem _ambient = default!;

    protected override void OnThresholdChanged(Entity<AmbientSoundOnThresholdComponent> ent, ref CurrentThresholdChangedEvent args)
    {
        if (args.NewThreshold is not { } newThreshold)
            return;

        if (!ent.Comp.Sounds.TryGetValue(newThreshold, out var sound))
            return;

        _ambient.SetSound(ent, sound);
    }
}

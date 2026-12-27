using Content.Shared._Impstation.StagedThreshold.Components.Value;
using Content.Shared.Audio;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class AmbientVolumeOnValueSystem : BaseXOnValueSystem<AmbientVolumeOnValueComponent>
{
    [Dependency] private readonly SharedAmbientSoundSystem _ambient = default!;

    protected override void OnValueChanged(Entity<AmbientVolumeOnValueComponent> ent, ref CurrentValueChangedEvent args)
    {
        var calculatedVolume = args.Value / ent.Comp.Divisor - ent.Comp.Subtractor;
        var volume = MathF.Round(Math.Clamp(calculatedVolume, ent.Comp.MinVolume, ent.Comp.MaxVolume));

        _ambient.SetVolume(ent, volume);
    }
}

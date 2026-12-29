using Content.Shared._Impstation.StagedThreshold.Components.Value;
using Content.Shared.Audio;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class AmbientVolumeOnValueSystem : BaseXOnValueSystem<AmbientVolumeOnValueComponent>
{
    [Dependency] private readonly SharedAmbientSoundSystem _ambient = default!;

    protected override void OnValueChanged(Entity<AmbientVolumeOnValueComponent> ent, ref CurrentValueChangedEvent args)
    {
        var clampedVolume = Math.Clamp(args.NewValue / ent.Comp.Divisor, 0f, 1f);
        var volume = MathF.Round(MathHelper.Lerp(ent.Comp.MinVolume, ent.Comp.MaxVolume, clampedVolume));

        _ambient.SetVolume(ent, volume);
    }
}

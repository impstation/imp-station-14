using Content.Shared._Impstation.StagedThreshold.Components.Value;
using Content.Shared.Audio;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class AmbientVolumeOnValueSystem : BaseXOnValueSystem<AmbientVolumeOnValueComponent>
{
    [Dependency] private readonly SharedAmbientSoundSystem _ambient = default!;

    protected override void OnValueChanged(Entity<AmbientVolumeOnValueComponent> ent, ref StagedThresholdValueChangedEvent args)
    {
        var blend = Math.Clamp(args.NewValue / ent.Comp.MaxValue, 0f, 1f);
        var volume = MathF.Round(MathHelper.Lerp(ent.Comp.StartVolume, ent.Comp.EndVolume, blend));

        _ambient.SetVolume(ent, volume);
    }
}

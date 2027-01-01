using System.Numerics;
using Content.Shared._Impstation.StagedThreshold.Components.Value;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class LightColorOnValueSystem : BaseXOnValueSystem<LightColorOnValueComponent>
{
    [Dependency] private readonly SharedPointLightSystem _light = default!;

    protected override void OnValueChanged(Entity<LightColorOnValueComponent> ent, ref StagedThresholdValueChangedEvent args)
    {
        if (!_light.TryGetLight(ent, out var light))
            return;

        var hsvStart = Color.ToHsv(ent.Comp.StartColor);
        var hsvEnd = Color.ToHsv(ent.Comp.EndColor);
        var ratio = Math.Clamp(StagedThreshold.GetHighestThresholdRatio(ent.Owner, args.Key), 0f, 1f);
        var hsvFinal = Vector4.Lerp(hsvStart, hsvEnd, ratio);

        _light.SetColor(ent, Color.FromHsv(hsvFinal), light);
    }
}


using Content.Shared._Impstation.StagedThreshold.Components.Value;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class LightValuesOnValueSystem : BaseXOnValueSystem<LightValuesOnValueComponent>
{
    [Dependency] private readonly SharedPointLightSystem _light = default!;

    protected override void OnValueChanged(Entity<LightValuesOnValueComponent> ent, ref CurrentValueChangedEvent args)
    {
        if (!_light.TryGetLight(ent, out var light))
            return;

        var clampedScalar = Math.Clamp(args.NewValue / ent.Comp.Divisor, 0f, 1f);
        var scalar = MathHelper.Lerp(ent.Comp.MinScalar, ent.Comp.MaxScalar, clampedScalar);

        _light.SetEnergy(ent, ent.Comp.BaseEnergy * scalar, light);
        _light.SetRadius(ent, ent.Comp.BaseRadius * scalar, light);
    }
}

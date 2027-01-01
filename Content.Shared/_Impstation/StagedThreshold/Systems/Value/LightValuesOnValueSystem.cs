using Content.Shared._Impstation.StagedThreshold.Components.Value;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class LightValuesOnValueSystem : BaseXOnValueSystem<LightValuesOnValueComponent>
{
    [Dependency] private readonly SharedPointLightSystem _light = default!;

    protected override void OnValueChanged(Entity<LightValuesOnValueComponent> ent, ref StagedThresholdValueChangedEvent args)
    {
        if (!_light.TryGetLight(ent, out var light))
            return;

        var blend = Math.Clamp(args.NewValue / ent.Comp.MaxValue, 0f, 1f);
        _light.SetEnergy(ent, MathHelper.Lerp(ent.Comp.StartEnergy, ent.Comp.EndEnergy, blend), light);
        _light.SetRadius(ent, MathHelper.Lerp(ent.Comp.StartRadius, ent.Comp.EndRadius, blend), light);
    }
}

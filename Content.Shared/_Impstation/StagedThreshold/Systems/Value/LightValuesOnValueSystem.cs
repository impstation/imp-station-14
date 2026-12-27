
using Content.Shared._Impstation.StagedThreshold.Components.Value;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class LightValuesOnValueSystem : BaseXOnValueSystem<LightValuesOnValueComponent>
{
    [Dependency] private readonly SharedPointLightSystem _light = default!;

    protected override void OnValueChanged(Entity<LightValuesOnValueComponent> ent, ref CurrentValueChangedEvent args)
    {
        if (!_light.TryGetLight(ent, out var light))
            return;

        var scalar = Math.Clamp(ent.Comp.BaseValue + args.Value / ent.Comp.Divisor, ent.Comp.MinScalar, ent.Comp.MaxScalar);

        _light.SetEnergy(ent, scalar * ent.Comp.EnergyScalar, light);
        _light.SetRadius(ent, scalar * ent.Comp.RadiusScalar, light);
    }
}

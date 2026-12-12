using Content.Server.GameTicking.Rules;
using Content.Server.Light.EntitySystems;
using Content.Shared.GameTicking.Components;
using Content.Shared.Light.Components;
using Content.Shared.Light.EntitySystems;
using Robust.Shared.Prototypes;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Recolors bulbs in a randomized subset of station powered lights.
/// </summary>
public sealed class LightBulbColorRule : SlasherPulseGameRuleSystem<LightBulbColorRuleComponent>
{
    [Dependency] private readonly PoweredLightSystem _poweredLight = default!;
    [Dependency] private readonly SharedLightBulbSystem _bulb = default!;

    /// <inheritdoc/>
    protected override void Started(EntityUid uid, LightBulbColorRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (!TryGetPulseStation(out var chosenStation))
            return;

        var lights = new List<EntityUid>();
        var query = AllEntityQuery<PoweredLightComponent>();
        while (query.MoveNext(out var lightUid, out _))
        {
            if (!IsOnPulseStation(lightUid, chosenStation))
                continue;

            lights.Add(lightUid);
        }

        if (lights.Count == 0)
            return;

        RobustRandom.Shuffle(lights);
        var replaceCount = RobustRandom.Next(component.Lights.Min, component.Lights.Max + 1);
        replaceCount = Math.Clamp(replaceCount, 1, lights.Count);

        for (var i = 0; i < replaceCount; i++)
        {
            var light = lights[i];
            if (!TryComp<PoweredLightComponent>(light, out var lightComp))
                continue;

            var bulb = _poweredLight.GetBulb(light, lightComp);
            if (bulb is not { } bulbUid)
                continue;

            _bulb.SetColor(bulbUid, component.BulbColor);
        }
    }
}

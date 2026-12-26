using Content.Server._Impstation.StationEvents.Components;
using Content.Server.Light.EntitySystems;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;
using Content.Shared.Light.Components;
using Robust.Shared.Random;

namespace Content.Server._Impstation.StationEvents.Events;

/// <summary>
/// This event causes a portion of the lights to blink while the game rule is running.
/// </summary>
public sealed class BlinkingLightsRule : StationEventSystem<BlinkingLightsRuleComponent>
{
    [Dependency] private readonly PoweredLightSystem _poweredLight = default!;
    private EntityQuery<PoweredLightComponent> _lightQuery;

    public override void Initialize()
    {
        base.Initialize();

        _lightQuery = GetEntityQuery<PoweredLightComponent>();
    }

    protected override void Started(EntityUid uid, BlinkingLightsRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        var query = EntityQueryEnumerator<PoweredLightComponent>();
        while (query.MoveNext(out var light, out var lightComp))
        {
            // We do not want to affect lights that are already blinking
            // It might be caused by ghosts or the variation pass, or otherwise is not controlled by us.
            if (lightComp.IsBlinking)
                continue;

            if (!RobustRandom.Prob(component.LightBlinkChance))
                continue;

            component.AffectedLights.Add(light, lightComp.IgnoreGhostsBoo);
            _poweredLight.ToggleBlinkingLight(light, lightComp, true);
            // Prevent ghosts from playing with the lights during this time.
            _poweredLight.ToggleIgnoreGhostBoo(light, lightComp, true);
        }
    }

    protected override void Ended(EntityUid uid, BlinkingLightsRuleComponent component, GameRuleComponent gameRule, GameRuleEndedEvent args)
    {
        base.Ended(uid, component, gameRule, args);

        foreach (var (light, previouslyIgnoredGhostBoo) in component.AffectedLights)
        {
            if (!_lightQuery.TryComp(light, out var lightComp))
                continue;

            _poweredLight.ToggleBlinkingLight(light, lightComp, false);
            _poweredLight.ToggleIgnoreGhostBoo(light, lightComp, previouslyIgnoredGhostBoo);
        }

        component.AffectedLights.Clear();
    }
}

using Content.Server.GameTicking.Rules;
using Content.Server.Ghost;
using Content.Server.Ghost.Components;
using Content.Shared.GameTicking.Components;
using Content.Shared.Light.Components;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Triggers ghost boo interactions on a randomized set of station targets.
/// </summary>
public sealed class GhostBooRule : SlasherPulseGameRuleSystem<GhostBooRuleComponent>
{
    [Dependency] private readonly GhostSystem _ghost = default!;

    /// <inheritdoc/>
    protected override void Started(EntityUid uid, GhostBooRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (!TryGetPulseStation(out var chosenStation))
            return;

        var candidates = new HashSet<EntityUid>();

        if (component.IncludeLights)
        {
            var lightQuery = EntityQueryEnumerator<PoweredLightComponent>();
            while (lightQuery.MoveNext(out var lightUid, out _))
            {
                if (!IsOnPulseStation(lightUid, chosenStation))
                    continue;

                candidates.Add(lightUid);
            }
        }

        if (component.IncludeSpeakers)
        {
            var speakerQuery = EntityQueryEnumerator<SpookySpeakerComponent>();
            while (speakerQuery.MoveNext(out var speakerUid, out _))
            {
                if (!IsOnPulseStation(speakerUid, chosenStation))
                    continue;

                candidates.Add(speakerUid);
            }
        }

        if (candidates.Count == 0)
            return;

        var shuffled = new List<EntityUid>(candidates);
        RobustRandom.Shuffle(shuffled);

        var targetCount = Math.Clamp(RobustRandom.Next(component.MinTargets, component.MaxTargets + 1), 1, shuffled.Count);
        for (var i = 0; i < targetCount; i++)
        {
            _ghost.DoGhostBooEvent(shuffled[i]);
        }
    }
}

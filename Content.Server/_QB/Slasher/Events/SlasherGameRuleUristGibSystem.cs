using Content.Server.Chat.Systems;
using Content.Server.GameTicking.Rules;
using Content.Shared.Coordinates.Helpers;
using Content.Shared.GameTicking.Components;
using Content.Shared.Gibbing;
using Content.Shared.Maps;
using Content.Shared.Mind;
using Content.Shared.Physics;
using Content.Shared.QB.Slasher.Components;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;

namespace Content.Server.QB.Slasher.Events;

public sealed class SlasherGameRuleUristGibSystem : SlasherPulseGameRuleSystem<SlasherGameRuleUristGibComponent>
{
    [Dependency] private readonly GibbingSystem _gibbing = default!;
    [Dependency] private readonly ChatSystem _chat = default!;
    [Dependency] private readonly SharedMapSystem _map = default!;
    [Dependency] private readonly IMapManager _mapManager = default!;
    [Dependency] private readonly SharedMindSystem _mind = default!;
    [Dependency] private readonly TurfSystem _turf = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    /// <summary>Spawns a screaming decoy near living crew and schedules its gib.</summary>
    protected override void Started(EntityUid uid, SlasherGameRuleUristGibComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (component.UristPrototypes.Count == 0 || !TryGetPulseStation(out var station))
            return;

        var candidates = new List<EntityUid>();
        foreach (var mind in _mind.GetAliveHumans())
        {
            if (mind.Comp.OwnedEntity is not { } crew || TerminatingOrDeleted(crew) ||
                HasComp<SlasherRoleComponent>(crew) || !IsOnPulseStation(crew, station))
                continue;

            candidates.Add(crew);
        }

        if (candidates.Count == 0)
            return;

        var target = candidates[RobustRandom.Next(candidates.Count)];
        var spawnCoords = ResolveSpawnNearTarget(target, Math.Max(0, component.SpawnRange));
        var uristProto = component.UristPrototypes[RobustRandom.Next(component.UristPrototypes.Count)];
        var urist = Spawn(uristProto, spawnCoords);
        _chat.TryEmoteWithChat(urist, "Scream");

        component.SpawnedUrist = urist;
        component.GibAt = Timing.CurTime + component.GibDelay;
    }

    /// <summary>Gibs the decoy once the scream has had time to play, then ends the rule.</summary>
    protected override void ActiveTick(EntityUid uid, SlasherGameRuleUristGibComponent component, GameRuleComponent gameRule, float frameTime)
    {
        if (component.SpawnedUrist is { } urist && !TerminatingOrDeleted(urist))
        {
            if (Timing.CurTime < component.GibAt)
                return;

            component.SpawnedUrist = null;
            _gibbing.Gib(urist);
        }

        GameTicker.EndGameRule(uid, gameRule);
    }

    /// <summary>Removes a decoy left behind if the rule ends early.</summary>
    protected override void Ended(EntityUid uid, SlasherGameRuleUristGibComponent component, GameRuleComponent gameRule, GameRuleEndedEvent args)
    {
        base.Ended(uid, component, gameRule, args);

        if (component.SpawnedUrist is { } urist && !TerminatingOrDeleted(urist))
            QueueDel(urist);

        component.SpawnedUrist = null;
    }

    /// <summary>Picks a clear tile near the target, falling back to the target's coordinates.</summary>
    private EntityCoordinates ResolveSpawnNearTarget(EntityUid target, int range)
    {
        var targetMap = _transform.GetMapCoordinates(target);
        if (!_mapManager.TryFindGridAt(targetMap, out var gridUid, out var gridComp))
            return Transform(target).Coordinates;

        var candidates = new List<TileRef>();
        var area = new Circle(targetMap.Position, range);
        foreach (var tile in _map.GetTilesIntersecting(gridUid, gridComp, area))
        {
            if (!_turf.IsSpace(tile) && !_turf.IsTileBlocked(tile, CollisionGroup.Impassable))
                candidates.Add(tile);
        }

        if (candidates.Count == 0)
            return Transform(target).Coordinates;

        var chosen = candidates[RobustRandom.Next(candidates.Count)];
        return _map.GridTileToLocal(gridUid, gridComp, chosen.GridIndices).SnapToGrid();
    }
}

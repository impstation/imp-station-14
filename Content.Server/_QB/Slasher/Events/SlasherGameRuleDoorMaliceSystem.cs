using System.Numerics;
using Content.Server.GameTicking.Rules;
using Content.Shared.QB.Slasher.Components;
using Content.Shared.Doors.Components;
using Content.Shared.Doors.Systems;
using Content.Shared.GameTicking.Components;
using Content.Shared.Mind;
using Content.Shared.Station.Components;
using Robust.Shared.Map;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Periodically toggles doors near selected non-slasher players for the duration of the event.
/// </summary>
public sealed class SlasherGameRuleDoorMaliceSystem : SlasherPulseGameRuleSystem<SlasherGameRuleDoorMaliceComponent>
{
    [Dependency] private readonly SharedDoorSystem _door = default!;
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly SharedMindSystem _mind = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    /// <summary>Chooses the station and the crew this pulse will follow.</summary>
    protected override void Started(EntityUid uid, SlasherGameRuleDoorMaliceComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);
        if (!TryGetPulseStation(out var station) || station is not { } stationUid)
            return;

        component.TargetStation = stationUid;
        SelectTargetPlayers(component, stationUid);
        component.NextPulseAt = Timing.CurTime;
        component.AffectedDoors.Clear();
    }

    /// <summary>Runs the next door pulse when its interval elapses.</summary>
    protected override void ActiveTick(EntityUid uid, SlasherGameRuleDoorMaliceComponent component, GameRuleComponent gameRule, float frameTime)
    {
        base.ActiveTick(uid, component, gameRule, frameTime);

        if (Timing.CurTime < component.NextPulseAt)
            return;

        PulseNearbyDoors(uid, component);
        component.NextPulseAt = Timing.CurTime + TimeSpan.FromSeconds(component.PulseIntervalSeconds);
    }

    /// <summary>
    /// Chooses a fixed set of non-slasher players for the pulse duration.
    /// </summary>
    private void SelectTargetPlayers(SlasherGameRuleDoorMaliceComponent component, EntityUid station)
    {
        component.TargetPlayers.Clear();
        var players = GetNonSlasherPlayers(station);
        if (players.Count == 0)
            return;

        RobustRandom.Shuffle(players);
        var selectedPlayerCount = Math.Clamp(component.TargetPlayerCount, 1, players.Count);
        for (var i = 0; i < selectedPlayerCount; i++)
        {
            if (Exists(players[i]))
                component.TargetPlayers.Add(players[i]);
        }
    }

    /// <summary>Looks up doors around each target's current location and tracks those touched for cleanup.</summary>
    private void PulseNearbyDoors(EntityUid uid, SlasherGameRuleDoorMaliceComponent component)
    {
        if (component.TargetStation is not { } station)
            return;

        var radiusSq = component.DoorRadius * component.DoorRadius;
        var doorPositions = new List<(EntityUid Uid, Vector2 Position)>();

        foreach (var player in component.TargetPlayers)
        {
            if (!Exists(player) || !IsOnPulseStation(player, station))
                continue;

            if (!TryComp<TransformComponent>(player, out var xform) || xform.MapID == MapId.Nullspace)
                continue;

            doorPositions.Clear();
            foreach (var door in _lookup.GetEntitiesInRange(player, component.DoorRadius))
            {
                if (HasComp<DoorComponent>(door) && IsOnPulseStation(door, station))
                    doorPositions.Add((door, _transform.GetWorldPosition(door)));
            }

            var playerPos = _transform.GetWorldPosition(player);
            var nearbyDoors = GetNearbyDoors(playerPos, radiusSq, doorPositions);
            if (nearbyDoors.Count == 0)
                continue;

            RobustRandom.Shuffle(nearbyDoors);
            var selectedDoorCount = Math.Clamp(component.DoorsPerPlayer, 1, nearbyDoors.Count);

            for (var i = 0; i < selectedDoorCount; i++)
            {
                var doorUid = nearbyDoors[i];
                if (TerminatingOrDeleted(doorUid) || !TryComp<DoorComponent>(doorUid, out _) ||
                    Transform(doorUid).MapID != xform.MapID || !IsOnPulseStation(doorUid, station))
                    continue;

                _door.TryToggleDoor(doorUid);
                component.AffectedDoors.Add(doorUid);
            }
        }
    }

    /// <summary>Builds the target pool from living crew on the selected station.</summary>
    private List<EntityUid> GetNonSlasherPlayers(EntityUid station)
    {
        var players = new List<EntityUid>();
        foreach (var mind in _mind.GetAliveHumans())
        {
            if (mind.Comp.OwnedEntity is not { } playerEnt || TerminatingOrDeleted(playerEnt))
                continue;

            if (HasComp<SlasherRoleComponent>(playerEnt))
                continue;

            if (!TryComp<TransformComponent>(playerEnt, out var xform) || xform.MapID == MapId.Nullspace)
                continue;

            if (!TryComp<StationMemberComponent>(xform.GridUid, out var stationMember))
                continue;

            if (stationMember.Station != station)
                continue;

            players.Add(playerEnt);
        }

        return players;
    }

    /// <summary>Filters the door candidates by distance from the player's position.</summary>
    private static List<EntityUid> GetNearbyDoors(
        Vector2 playerPos,
        float radiusSq,
        List<(EntityUid Uid, Vector2 Position)> doorPositions)
    {
        var nearbyDoors = new List<EntityUid>();
        foreach (var (doorUid, doorPos) in doorPositions)
        {
            if ((doorPos - playerPos).LengthSquared() <= radiusSq)
                nearbyDoors.Add(doorUid);
        }

        return nearbyDoors;
    }

    /// <summary>Closes any open doors this pulse touched.</summary>
    protected override void Ended(EntityUid uid, SlasherGameRuleDoorMaliceComponent component, GameRuleComponent gameRule, GameRuleEndedEvent args)
    {
        base.Ended(uid, component, gameRule, args);

        foreach (var doorUid in component.AffectedDoors)
        {
            if (TerminatingOrDeleted(doorUid) || !TryComp<DoorComponent>(doorUid, out var door) || door.State != DoorState.Open)
                continue;

            _door.TryClose(doorUid, door);
        }
    }
}

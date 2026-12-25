using Content.Server._Impstation.StationEvents.Components;
using Content.Server.AlertLevel;
using Content.Server.Announcements.Systems;
using Content.Server.RoundEnd;
using Content.Server.StationEvents.Components;
using Content.Server.StationEvents.Events;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared.GameTicking.Components;
using Content.Shared.Maps;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server._Impstation.StationEvents.Events;

/// <summary>
///     Manages <see cref="CascadeRuleComponent"/>
/// </summary>
public sealed class CascadeRule : StationEventSystem<CascadeRuleComponent>
{
    [Dependency] private readonly SharedMapSystem _map = default!;
    [Dependency] private readonly AlertLevelSystem _alertLevelSystem = default!;
    [Dependency] private readonly AnnouncerSystem _announcer = default!;
    [Dependency] private readonly RoundEndSystem _roundEndSystem = default!;
    private static readonly ProtoId<ContentTileDefinition> CrystalMassPlating = "PlatingCrystalMass";
    private static readonly ProtoId<SupermatterDelaminationPrototype> CascadeDelamination = "CascadeSupermatterDelamination";
    private static readonly EntProtoId CrystalBulb = "CrystalBulbSpreader";
    private static readonly EntProtoId Singularity = "Singularity";

    protected override void Added(EntityUid uid, CascadeRuleComponent comp, GameRuleComponent gameRule, GameRuleAddedEvent args)
    {
        base.Added(uid, comp, gameRule, args);

        if (!TryGetRandomStation(out var station))
            return;

        _alertLevelSystem.SetLevel(station.Value, "delta", true, true, true);

        var tile = new Tile(PrototypeManager.Index(CrystalMassPlating).TileId);

        var query = EntityQueryEnumerator<SupermatterComponent, TransformComponent>();
        while (query.MoveNext(out _, out var sm, out var xform))
        {
            if (sm.PreferredDelamination != CascadeDelamination || sm.DelaminationTime > Timing.CurTime)
                continue;

            if (xform.GridUid is not { } grid)
                continue;

            if (!TryComp<MapGridComponent>(grid, out var mapGrid))
                continue;

            _map.SetTile(grid, mapGrid, xform.Coordinates, tile);
            Spawn(CrystalBulb, xform.Coordinates);
            break;
        }

        // Even if a supermatter is not found, will spawn crystal mass
        // Admins surely won't accidently add this gamerule right...
        var count = comp.MinMaxCrystalMassSpawn.Next(RobustRandom);
        for (var i = 0; i < count; i++)
        {
            if (!TryFindRandomTile(out _, out _, out var targetGrid, out var coords))
                continue;

            if (!TryComp<MapGridComponent>(targetGrid, out var mapGrid))
                continue;

            _map.SetTile(targetGrid, mapGrid, coords, tile);
            Spawn(CrystalBulb, coords);
        }
    }

    protected override void Started(EntityUid uid, CascadeRuleComponent comp, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, comp, gameRule, args);

        _announcer.SendAnnouncement(
            _announcer.GetAnnouncementId("commandReport"),
            Filter.Broadcast(),
            "resonance-cascade-announcement-begin",
            "resonance-cascade-announcement-sender",
            colorOverride: Color.Cyan
        );
    }

    protected override void ActiveTick(EntityUid uid, CascadeRuleComponent comp, GameRuleComponent gameRule, float frameTime)
    {
        base.ActiveTick(uid, comp, gameRule, frameTime);

        if (comp.MidRuleAnnouncementCompleted)
            return;

        if (!TryComp<StationEventComponent>(uid, out var stationEvent))
            return;

        if (stationEvent.EndTime - Timing.CurTime <= stationEvent.Duration / 2)
        {
            comp.MidRuleAnnouncementCompleted = true;
            _announcer.SendAnnouncement(
                _announcer.GetAnnouncementId("commandReport"),
                Filter.Broadcast(),
                "resonance-cascade-announcement-middle",
                "resonance-cascade-announcement-sender",
                colorOverride: Color.Cyan
            );
        }
    }

    protected override void Ended(EntityUid uid, CascadeRuleComponent comp, GameRuleComponent gameRule, GameRuleEndedEvent args)
    {
        base.Ended(uid, comp, gameRule, args);

        _roundEndSystem.EndRound();

        var count = comp.MinMaxSingularity.Next(RobustRandom);
        for (var i = 0; i < count; i++)
            if (TryFindRandomTile(out _, out _, out _, out var coords))
                Spawn(Singularity, coords);
    }
}

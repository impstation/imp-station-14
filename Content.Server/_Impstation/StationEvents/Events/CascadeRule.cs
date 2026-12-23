using Content.Server._Impstation.StationEvents.Components;
using Content.Server.AlertLevel;
using Content.Server.Announcements.Systems;
using Content.Server.RoundEnd;
using Content.Server.StationEvents.Components;
using Content.Server.StationEvents.Events;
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
    private static readonly EntProtoId CrystalBulb = "CrystalBulbSpreader";
    private static readonly EntProtoId Singularity = "Singularity";
    private static readonly string CommandAnnouncementId = "commandReport";

    protected override void Added(EntityUid uid, CascadeRuleComponent comp, GameRuleComponent gameRule, GameRuleAddedEvent args)
    {
        base.Added(uid, comp, gameRule, args);

        if (!TryGetRandomStation(out var station))
            return;

        _alertLevelSystem.SetLevel(station.Value, "delta", true, true, true);

        var tile = new Tile(PrototypeManager.Index(CrystalMassPlating).TileId);

        // IMP TODO: rework this to work with ported sys
        // var query = EntityQueryEnumerator<SupermatterComponent>();
        // while (query.MoveNext(out var supermatterUid, out var sm))
        // {
        //     if (sm.PreferredDelaminationProtoId == CascadeDelamPrototypeId && sm.DelaminationTime <= Timing.CurTime)
        //     {
        //         SpawnSupermatterCrystalMass(supermatterUid, comp, tile);
        //         break;
        //     }
        // }

        // Even if a supermatter is not found, will spawn crystal mass
        // Admins surely won't accidently add this gamerule right...
        SpawnRandomCrystalMass(comp, tile);
    }

    // private void SpawnSupermatterCrystalMass(EntityUid supermatterUid, CascadeRuleComponent comp, Tile tile)
    // {
    //     var xform = Transform(supermatterUid);
    //     var gridUid = xform.GridUid;

    //     if (!TryComp<MapGridComponent>(gridUid, out var supermatterMapGrid))
    //         return;

    //     _map.SetTile(gridUid.Value, supermatterMapGrid, xform.Coordinates, tile);
    //     Spawn(comp.CrystalBulbPrototype, xform.Coordinates);
    // }

    private void SpawnRandomCrystalMass(CascadeRuleComponent comp, Tile tile)
    {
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
            _announcer.GetAnnouncementId(CommandAnnouncementId),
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
                _announcer.GetAnnouncementId(CommandAnnouncementId),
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

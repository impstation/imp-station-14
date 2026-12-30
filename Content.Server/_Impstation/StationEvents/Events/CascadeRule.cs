using Content.Server._Impstation.StationEvents.Components;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;
using Content.Shared.Maps;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;

namespace Content.Server._Impstation.StationEvents.Events;

/// <summary>
/// Manages <see cref="CascadeRuleComponent"/>
/// </summary>
public sealed class CascadeRule : StationEventSystem<CascadeRuleComponent>
{
    [Dependency] private readonly SharedMapSystem _map = default!;
    private static readonly ProtoId<ContentTileDefinition> CrystalMassPlating = "PlatingCrystalMass";
    private static readonly EntProtoId CrystalBulb = "CrystalBulbSpreader";

    protected override void Started(EntityUid uid, CascadeRuleComponent comp, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, comp, gameRule, args);

        var tile = new Tile(PrototypeManager.Index(CrystalMassPlating).TileId);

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
}

using System.Numerics;
using Content.Server.Spreader;
using Content.Shared._Impstation.Spreader;
using Content.Shared.Directions;
using Content.Shared.Maps;
using Content.Shared.Spreader;
using Content.Shared.Whitelist;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Utility;

namespace Content.Server._Impstation.Spreader;

public sealed class CrystalMassSystem : SharedCrystalMassSystem
{
    [Dependency] private readonly IMapManager _mapManager = default!;
    [Dependency] private readonly IPrototypeManager _prototype = default!;
    [Dependency] private readonly IRobustRandom _robustRandom = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedMapSystem _map = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly EntityWhitelistSystem _whitelist = default!;
    [Dependency] private readonly TileSystem _tile = default!;
    private static readonly ProtoId<EdgeSpreaderPrototype> CrystalMassGroup = "CrystalMass";
    private static readonly List<Direction> OffsetDirections = new()
    {
        Direction.North,
        Direction.South,
        Direction.East,
        Direction.West,
    };

    /// <summary>
    /// A list of grids to be reused to avoid allocating for each call.
    /// </summary>
    private List<Entity<MapGridComponent>> _grids = new();

    /// <summary>
    /// A list of tiles to be reused to avoid allocating for each call.
    /// </summary>
    private List<(Vector2i, Tile)> _tiles = new();

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<CrystalMassComponent, MapInitEvent>(OnMapInit);
        SubscribeLocalEvent<CrystalMassComponent, SpreadNeighborsEvent>(OnCrystalSpread);
    }

    private void OnMapInit(Entity<CrystalMassComponent> ent, ref MapInitEvent args)
    {
        var xform = Transform(ent);
        if (xform.GridUid is not { } gridUid)
            return;

        if (!TryComp<MapGridComponent>(gridUid, out var mapGrid))
            return;

        var bounds = GetBounds((gridUid, mapGrid), _transform.GetWorldPosition(xform));
        foreach (var uid in _lookup.GetEntitiesIntersecting(xform.MapID, bounds, LookupFlags.Uncontained))
        {
            if (uid == ent.Owner)
                continue;

            if (_whitelist.IsWhitelistPass(ent.Comp.DeletionBlacklist, uid))
                continue;

            // Popup text for nearby players could be added eventually
            if (_whitelist.IsWhitelistPass(ent.Comp.DeletionSoundWhitelist, uid))
                _audio.PlayPvs(ent.Comp.DustSound, xform.Coordinates);

            Del(uid);
        }
    }

    private void OnCrystalSpread(Entity<CrystalMassComponent> ent, ref SpreadNeighborsEvent args)
    {
        // Only occurs when surrounded by CrystalMass spreaders
        if (args.Neighbors.Count >= 4)
        {
            RemCompDeferred<ActiveEdgeSpreaderComponent>(ent);
            return;
        }

        if (_robustRandom.Prob(ent.Comp.SpreadChance))
            return;

        var prototype = _robustRandom.Prob(ent.Comp.SecondaryChance) ? ent.Comp.SecondarySpawnPrototype.Id : MetaData(ent).EntityPrototype?.ID;
        if (prototype == null)
        {
            RemCompDeferred<ActiveEdgeSpreaderComponent>(ent);
            return;
        }

        var xform = Transform(ent);
        if (xform.GridUid is not { } gridUid)
            return;

        if (!TryComp<MapGridComponent>(gridUid, out var mapGrid))
            return;

        var dir = _robustRandom.Pick(OffsetDirections);
        var neighborCoords = xform.Coordinates.Offset(dir);
        var mapCoords = _transform.ToMapCoordinates(neighborCoords);
        var bounds = GetBounds((gridUid, mapGrid), mapCoords.Position);

        HandleTiles((gridUid, mapGrid), xform.MapID, bounds, neighborCoords, ent.Comp.MassPlating);

        var neighborUid = Spawn(prototype, neighborCoords);
        DebugTools.Assert(HasComp<EdgeSpreaderComponent>(neighborUid));
        DebugTools.Assert(HasComp<ActiveEdgeSpreaderComponent>(neighborUid));
        DebugTools.Assert(Comp<EdgeSpreaderComponent>(neighborUid).Id == CrystalMassGroup);

        if (_robustRandom.Prob(ent.Comp.SpawningAudioChance))
            _audio.PlayPvs(ent.Comp.SpawningCrystalSound, neighborCoords);

        args.Updates--;
    }

    private void HandleTiles(Entity<MapGridComponent> originGrid, MapId mapId, Box2Rotated bounds, EntityCoordinates neighborCoords, ProtoId<ContentTileDefinition> replacementTile)
    {
        _grids.Clear();
        _mapManager.FindGridsIntersecting(mapId, bounds, ref _grids);

        // Locating every intersecting grid in the neighbor CrystalMass is about to spread to
        foreach (var grid in _grids)
        {
            if (grid == originGrid)
                continue;

            _tiles.Clear();

            // Locating every tile within those intersecting grids that are within bounds
            var tiles = _map.GetTilesIntersecting(grid.Owner, grid.Comp, bounds);
            foreach (var tile in tiles)
                _tiles.Add((tile.GridIndices, Tile.Empty));

            _map.SetTiles(grid, _tiles);
        }

        var tileDef = _prototype.Index(replacementTile);
        var variant = _tile.PickVariant(tileDef);
        _map.SetTile(originGrid, neighborCoords, new Tile(tileDef.TileId, 0, variant));
    }

    private Box2Rotated GetBounds(Entity<MapGridComponent> grid, Vector2 pos)
    {
        var rot = _transform.GetWorldRotation(grid);
        // This is scaled to 95 % so it doesn't encompass walls on other tiles.
        var box = Box2.CenteredAround(pos, Vector2.One).Scale(0.95f * grid.Comp.TileSize);
        return new Box2Rotated(box, rot, box.Center);
    }
}

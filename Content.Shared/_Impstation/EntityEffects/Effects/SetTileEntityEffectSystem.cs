using Content.Shared.EntityEffects;
using Content.Shared.Maps;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.EntityEffects.Effects;

/// <inheritdoc cref="EntityEffectSystem{T,TEffect}"/>
public sealed partial class SetTileEntityEffectSystem : EntityEffectSystem<TransformComponent, SetTile>
{
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly SharedMapSystem _map = default!;

    protected override void Effect(Entity<TransformComponent> entity, ref EntityEffectEvent<SetTile> args)
    {
        if (entity.Comp.GridUid is not { } grid)
            return;

        if (!TryComp<MapGridComponent>(grid, out var mapGrid))
            return;

        var tile = new Tile(_proto.Index(args.Effect.Tile).TileId);
        _map.SetTile(grid, mapGrid, entity.Comp.Coordinates, tile);
    }
}

/// <inheritdoc cref="EntityEffect"/>
public sealed partial class SetTile : EntityEffectBase<SetTile>
{
    [DataField(required: true)]
    public ProtoId<ContentTileDefinition> Tile;

    public override string EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys) =>
        Loc.GetString("entity-effect-guidebook-set-tile", ("chance", Probability), ("tile", Loc.GetString(prototype.Index(Tile).Name)));
}

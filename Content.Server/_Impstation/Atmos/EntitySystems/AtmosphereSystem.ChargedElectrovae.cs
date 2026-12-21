using Content.Server.Atmos.Components;
using Content.Shared._Impstation.Atmos;
using Content.Shared.Atmos;

namespace Content.Server.Atmos.EntitySystems;

public sealed partial class AtmosphereSystem
{
    public void ChargedElectrovaeExpose(Entity<GridAtmosphereComponent?> ent, TileAtmosphere tile, float intensity)
    {
        if (!_atmosQuery.Resolve(ent, ref ent.Comp))
            return;

        if (!tile.ChargedEffect.Active)
            ent.Comp.ChargedElectrovaeTiles.Add(tile);

        tile.ChargedEffect.Active = true;
        tile.ChargedEffect.Intensity = Math.Clamp(intensity, 0f, 1f);
    }

    /// <summary>
    /// Processes charged electrovae effects on a tile
    /// This follows the same pattern as hotspot processing
    /// </summary>
    private void ProcessChargedElectrovae(Entity<GridAtmosphereComponent> ent, TileAtmosphere tile)
    {
        var atmosphere = ent.Comp;

        if (!tile.ChargedEffect.Active)
            return;

        var mixture = tile.Air;
        if (mixture == null)
        {
            tile.ChargedEffect = default;
            atmosphere.ChargedElectrovaeTiles.Remove(tile);
            return;
        }

        var chargedMoles = mixture.GetMoles(Gas.ChargedElectrovae);
        if (chargedMoles < Atmospherics.ChargedElectrovaeMinimumMoles
            || mixture.GetMoles(Gas.Oxygen) < Atmospherics.ChargedElectrovaeMinimumMoles)
        {
            tile.ChargedEffect = default;
            atmosphere.ChargedElectrovaeTiles.Remove(tile);
            return;
        }

        AddActiveTile(atmosphere, tile);

        tile.ChargedEffect.Intensity = Math.Min(chargedMoles / Atmospherics.ChargedElectrovaeIntensityDivisor, 1f);
        if (tile.ChargedEffect.Intensity < Atmospherics.ChargedElectrovaeMinimumIntensityToCharge)
            return;

        _entSet.Clear();
        _lookup.GetLocalEntitiesIntersecting(
            tile.GridIndex,
            tile.GridIndices,
            _entSet,
            0f);

        var ev = new TileChargedElectrovaeEvent(tile.ChargedEffect.Intensity, chargedMoles);
        foreach (var entity in _entSet)
            RaiseLocalEvent(entity, ref ev);
    }
}

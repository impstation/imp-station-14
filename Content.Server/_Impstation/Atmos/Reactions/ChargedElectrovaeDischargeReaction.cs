using Content.Server.Atmos;
using Content.Server.Atmos.EntitySystems;
using Content.Shared.Atmos;
using Content.Shared.Atmos.Reactions;
using JetBrains.Annotations;

namespace Content.Server._Impstation.Atmos.Reactions;

/// <summary>
/// Marks tiles with charged electrovae for discharge effects.
/// </summary>
[UsedImplicitly]
public sealed partial class ChargedElectrovaeDischargeReaction : IGasReactionEffect
{
    public ReactionResult React(GasMixture mixture, IGasMixtureHolder? holder, AtmosphereSystem atmosphereSystem, float heatScale)
    {
        var initialCE = mixture.GetMoles(Gas.ChargedElectrovae);

        // IMP TODO: have this burst the pipe with future pipe bursting or spew alot of lightning
        if (holder is TileAtmosphere tileAtmos)
        {
            var intensity = Math.Min(initialCE / Atmospherics.ChargedElectrovaeIntensityDivisor, 1f);
            atmosphereSystem.ChargedElectrovaeExpose(tileAtmos.GridIndex, tileAtmos, intensity);
        }

        // Slowly discharge via exponential decay: ChargedElectrovae -> Electrovae
        var decayAmount = initialCE * Atmospherics.ChargedElectrovaeDecayConstant;
        mixture.AdjustMoles(Gas.ChargedElectrovae, -decayAmount);
        mixture.AdjustMoles(Gas.Electrovae, decayAmount);

        return ReactionResult.Reacting;
    }
}

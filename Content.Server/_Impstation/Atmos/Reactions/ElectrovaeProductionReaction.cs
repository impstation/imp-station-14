using Content.Server.Atmos;
using Content.Server.Atmos.EntitySystems;
using Content.Shared.Atmos;
using Content.Shared.Atmos.Reactions;
using JetBrains.Annotations;

namespace Content.Server._Impstation.Atmos.Reactions;

/// <summary>
/// Produces electrovae from water vapor and nitrous oxide;
/// Chemical Equation: 11N₂O + 2H₂O → H₄N₂₂O₁₁ + O₂
/// (H₄N₂₂O₁₁ = Electrovae), and yes, O₂ is created;
/// So avoid having electrovae at high temperature if you don't want it rapidly changing to charged electrovae and discharging.
/// This reaction is temperature-dependent, with higher temperatures increasing efficiency.
/// Nitrogen acts as both a catalyst (enabling the reaction) and a limiter (preventing runaway production), is not consumed.
/// Carbon dioxide acts as an inhibitor, reducing or preventing the reaction when present.
/// </summary>
[UsedImplicitly]
public sealed partial class ElectrovaeProductionReaction : IGasReactionEffect
{
    public ReactionResult React(GasMixture mixture, IGasMixtureHolder? holder, AtmosphereSystem atmosphereSystem, float heatScale)
    {
        var initialN2 = mixture.GetMoles(Gas.Nitrogen);
        var initialN2O = mixture.GetMoles(Gas.NitrousOxide);
        var initialH2O = mixture.GetMoles(Gas.WaterVapor);
        var initialCO2 = mixture.GetMoles(Gas.CarbonDioxide);

        // The amount of catalyst determines the MAXIMUM amount of reaction that can occur.
        // 6% is the optimal catalyst proportion. We calculate a catalyst factor.
        var totalMoles = mixture.TotalMoles;

        var catalystProportion = initialN2 / totalMoles;
        var catalystFactor = Math.Clamp(catalystProportion / Atmospherics.ElectrovaeProductionNitrogenFactor, 0f, 1f);

        // CO2 acts as an inhibitor, higher concentrations reduce reaction rate
        var inhibitorProportion = initialCO2 / totalMoles;
        var inhibitorFactor = Math.Clamp(1f - inhibitorProportion / Atmospherics.ElectrovaeProductionInhibitorSensitivity, 0f, 1f);

        // Find the limiting reactant, respecting the 2:11 ratio.
        var maxSetsByH2O = initialH2O / Atmospherics.ElectrovaeProductionH2ORatio;
        var maxSetsByN2O = initialN2O / Atmospherics.ElectrovaeProductionN2ORatio;
        var possibleSets = Math.Min(maxSetsByH2O, maxSetsByN2O);

        // Apply catalyst limit: The reaction cannot proceed faster than the catalyst allows.
        possibleSets *= catalystFactor;
        possibleSets *= inhibitorFactor;

        // Yield is highest at high temperatures and drops to zero as temperature decreases.
        var efficiency = CalculateHeatBasedEfficiency(mixture.Temperature);

        // Scale the reaction by the thermal efficiency.
        var reactionSets = possibleSets * efficiency;
        if (reactionSets <= 0f)
            return ReactionResult.NoReaction;

        var h2oUsed = reactionSets * Atmospherics.ElectrovaeProductionH2ORatio;
        var n2oUsed = reactionSets * Atmospherics.ElectrovaeProductionN2ORatio;
        var electrovaeProduced = reactionSets;

        mixture.AdjustMoles(Gas.NitrousOxide, -n2oUsed);
        mixture.AdjustMoles(Gas.WaterVapor, -h2oUsed);
        mixture.AdjustMoles(Gas.Electrovae, electrovaeProduced);
        mixture.AdjustMoles(Gas.Oxygen, electrovaeProduced);

        return ReactionResult.Reacting;
    }

    /// <summary>
    /// Calculate production efficiency based on temperature
    /// </summary>
    private static float CalculateHeatBasedEfficiency(float temperature)
    {
        if (temperature <= Atmospherics.ElectrovaeProductionMinTemperature)
            return 0f;

        if (temperature >= Atmospherics.ElectrovaeProductionMaxTemperature)
            return 1f;

        var normalized = (temperature - Atmospherics.ElectrovaeProductionMinTemperature) / (Atmospherics.ElectrovaeProductionMaxTemperature - Atmospherics.ElectrovaeProductionMinTemperature);
        return MathF.Pow(normalized, Atmospherics.ElectrovaeProductionTemperatureExponent);
    }
}

using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.Supermatter.Components;
using JetBrains.Annotations;

namespace Content.Shared._Impstation.Supermatter.Systems;

public abstract partial class SharedSupermatterSystem
{
    /// <summary>
    /// Returns the integrity rounded to hundreds, e.g. 100.00%
    /// </summary>
    [PublicAPI]
    public float GetIntegrity(Entity<SupermatterComponent?, StagedThresholdComponent?> ent)
    {
        if (!Resolve(ent, ref ent.Comp1, ref ent.Comp2))
            return 0f;

        var percentage = StagedThreshold.GetHighestThresholdPercentage((ent.Owner, ent.Comp2), SupermatterConstants.DamageKey);
        return (1f - percentage) * 100;
    }

    [PublicAPI]
    public float GetHeatHealing(Entity<SupermatterComponent?, StagedThresholdComponent?> ent)
    {
        if (!Resolve(ent, ref ent.Comp1, ref ent.Comp2))
            return 0f;

        var heatHealing = ent.Comp1.HeatHealing / StagedThreshold.GetHighestThresholdValue((ent, ent.Comp2), SupermatterConstants.DamageKey);
        return heatHealing * 100;
    }
}

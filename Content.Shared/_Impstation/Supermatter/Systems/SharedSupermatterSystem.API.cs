using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.Supermatter.Components;
using JetBrains.Annotations;

namespace Content.Shared._Impstation.Supermatter.Systems;

public abstract partial class SharedSupermatterSystem
{
    /// <summary>
    /// Returns the integrity
    /// </summary>
    [PublicAPI]
    public float GetIntegrity(Entity<SupermatterComponent?, StagedThresholdComponent?> ent)
    {
        if (!Resolve(ent, ref ent.Comp1, ref ent.Comp2))
            return 0f;

        var damageRatio = StagedThreshold.GetHighestThresholdRatio((ent.Owner, ent.Comp2), SupermatterConstants.DamageKey);
        return MathHelper.Lerp(100f, 0f, damageRatio);
    }
}

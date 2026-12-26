using System.Diagnostics.CodeAnalysis;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

public abstract partial class StagedThresholdSystem<T> : EntitySystem where T : BaseStagedThresholdComponent
{
    public void ChangeCurrentValue(Entity<T?> ent, float value)
    {
        if (!Resolve(ent, ref ent.Comp))
            return;

        ent.Comp.CurrentValue += value;
        CheckThresholds((ent, ent.Comp)); // mabye have check threshold / that path null / resolved
        Dirty(ent);
    }

    // TODO make all these comps nullable / resolved and rename prob
    public bool TryGetPercentageForStagedThreshold(Entity<T> ent, ProtoId<StagedThresholdPrototype> threshold, float total, [NotNullWhen(true)] out float? percentage)
    {
        percentage = null;
        if (!TryGetThresholdForStagedThreshold(ent, threshold, out var value))
            return false;

        percentage = total / value;
        return true;
    }

    public bool TryGetThresholdForStagedThreshold(Entity<T> ent, ProtoId<StagedThresholdPrototype> threshold, [NotNullWhen(true)] out float? value)
    {
        value = null;

        foreach (var (compValue, compThreshold) in ent.Comp.StagedThresholds)
        {
            if (compThreshold == threshold)
            {
                value = compValue;
                return true;
            }
        }

        return false;
    }
}

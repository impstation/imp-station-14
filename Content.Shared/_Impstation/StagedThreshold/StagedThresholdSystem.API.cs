using System.Linq;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

public abstract partial class StagedThresholdSystem<T> : EntitySystem where T : BaseXThresholdComponent
{
    [PublicAPI]
    public void ChangeCurrentValue(Entity<T?> ent, float value)
    {
        if (!Resolve(ent, ref ent.Comp))
            return;

        ent.Comp.CurrentValue += value;
        var ev = new CurrentValueChangedEvent(ent.Comp.CurrentValue, ent.Comp.KeyOut);
        RaiseLocalEvent(ent, ref ev);

        CheckThresholds((ent, ent.Comp)); // mabye have check threshold / that path null / resolved
        Dirty(ent);
    }

    [PublicAPI]
    public float GetHighestThresholdPercentage(Entity<T?> ent)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        return ent.Comp.CurrentValue / ent.Comp.StagedThresholds.Keys.Last();
    }

    [PublicAPI]
    public float GetThresholdPercentage(Entity<T?> ent, ProtoId<StagedThresholdPrototype> threshold)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        return ent.Comp.CurrentValue / GetThresholdValue(ent, threshold);
    }

    [PublicAPI]
    public float GetThresholdValue(Entity<T?> ent, ProtoId<StagedThresholdPrototype> threshold)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        foreach (var (compValue, compThreshold) in ent.Comp.StagedThresholds)
            if (compThreshold == threshold)
                return compValue;

        return 0f;
    }
}

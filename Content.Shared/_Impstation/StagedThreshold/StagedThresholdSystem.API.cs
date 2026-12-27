using System.Linq;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

public sealed partial class StagedThresholdSystem : EntitySystem
{
    public const string DefaultThresholdKey = "threshold";

    [PublicAPI]
    public void ChangeCurrentValue(Entity<StagedThresholdComponent?> ent, float value, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return;

        var newVal = ent.Comp.CurrentValues.GetValueOrDefault(key) + value;
        ent.Comp.CurrentValues[key] = newVal;

        var ev = new CurrentValueChangedEvent(newVal, key);
        RaiseLocalEvent(ent, ref ev);

        CheckThresholds((ent, ent.Comp), key);
        Dirty(ent);
    }

    [PublicAPI]
    public float GetHighestThresholdPercentage(Entity<StagedThresholdComponent?> ent, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        if (!ent.Comp.StagedThresholds.TryGetValue(key, out var thresholds))
            return 0f;

        return ent.Comp.CurrentValues.GetValueOrDefault(key) / thresholds.Keys.Last();
    }

    [PublicAPI]
    public float GetThresholdPercentage(Entity<StagedThresholdComponent?> ent, ProtoId<StagedThresholdPrototype> threshold, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        return ent.Comp.CurrentValues.GetValueOrDefault(key) / GetThresholdValue(ent, threshold, key);
    }

    [PublicAPI]
    public float GetThresholdValue(Entity<StagedThresholdComponent?> ent, ProtoId<StagedThresholdPrototype> threshold, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        if (!ent.Comp.StagedThresholds.TryGetValue(key, out var thresholds))
            return 0f;

        foreach (var (compValue, compThreshold) in thresholds)
            if (compThreshold == threshold)
                return compValue;

        return 0f;
    }
}

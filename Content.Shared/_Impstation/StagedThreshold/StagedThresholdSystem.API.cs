using System.Linq;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

public sealed partial class StagedThresholdSystem
{
    public const string DefaultThresholdKey = "threshold";

    [PublicAPI]
    public void ChangeCurrentValue(Entity<StagedThresholdComponent?> ent, float amount, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return;

        var currentValue = ent.Comp.CurrentValues.GetValueOrDefault(key);
        SetCurrentValue(ent, currentValue + amount, key);
    }

    [PublicAPI]
    public void SetCurrentValue(Entity<StagedThresholdComponent?> ent, float value, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return;

        if (!ent.Comp.StagedThresholds.TryGetValue(key, out var data))
            return;

        var newValue = value;
        if (data.MinValue is { } min)
            newValue = Math.Max(min, newValue);
        if (data.MaxValue is { } max)
            newValue = Math.Min(max, newValue);

        var currentValuePopulated = ent.Comp.CurrentValues.TryGetValue(key, out var currentValue);
        if (currentValuePopulated && MathHelper.CloseTo(newValue, currentValue))
            return;

        ent.Comp.CurrentValues[key] = newValue;

        var ev = new StagedThresholdValueChangedEvent(currentValue, newValue, key);
        RaiseLocalEvent(ent, ref ev);

        CheckThresholds((ent, ent.Comp), key);
        Dirty(ent);
    }

    [PublicAPI]
    public float GetCurrentValue(Entity<StagedThresholdComponent?> ent, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        return ent.Comp.CurrentValues.GetValueOrDefault(key);
    }

    [PublicAPI]
    public bool TryGetCurrentThreshold(Entity<StagedThresholdComponent?> ent, out ProtoId<StagedThresholdPrototype> threshold, string key = DefaultThresholdKey)
    {
        threshold = default;
        if (!Resolve(ent, ref ent.Comp))
            return false;

        return ent.Comp.CurrentThresholds.TryGetValue(key, out threshold);
    }

    [PublicAPI]
    public bool IsLowestThresholdReached(Entity<StagedThresholdComponent?> ent, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        return ent.Comp.CurrentValues.GetValueOrDefault(key) >= GetLowestThresholdValue(ent, key);
    }

    [PublicAPI]
    public bool IsHighestThresholdReached(Entity<StagedThresholdComponent?> ent, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        return ent.Comp.CurrentValues.GetValueOrDefault(key) >= GetHighestThresholdValue(ent, key);
    }

    [PublicAPI]
    public bool IsThresholdReached(Entity<StagedThresholdComponent?> ent, ProtoId<StagedThresholdPrototype> threshold, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        return ent.Comp.CurrentValues.GetValueOrDefault(key) >= GetThresholdValue(ent, threshold, key);
    }

    [PublicAPI]
    public float GetHighestThresholdRatio(Entity<StagedThresholdComponent?> ent, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        return ent.Comp.CurrentValues.GetValueOrDefault(key) / GetHighestThresholdValue(ent, key);
    }

    [PublicAPI]
    public float GetLowestThresholdValue(Entity<StagedThresholdComponent?> ent, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        if (!ent.Comp.StagedThresholds.TryGetValue(key, out var data))
            return 0f;

        return data.Thresholds.Keys.First();
    }

    [PublicAPI]
    public float GetHighestThresholdValue(Entity<StagedThresholdComponent?> ent, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        if (!ent.Comp.StagedThresholds.TryGetValue(key, out var data))
            return 0f;

        return data.Thresholds.Keys.Last();
    }

    [PublicAPI]
    public float GetThresholdValue(Entity<StagedThresholdComponent?> ent, ProtoId<StagedThresholdPrototype> threshold, string key = DefaultThresholdKey)
    {
        if (!Resolve(ent, ref ent.Comp))
            return 0f;

        if (!ent.Comp.StagedThresholds.TryGetValue(key, out var data))
            return 0f;

        foreach (var (compValue, compThreshold) in data.Thresholds)
            if (compThreshold == threshold)
                return compValue;

        return 0f;
    }
}

using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

public sealed partial class StagedThresholdSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StagedThresholdComponent, MapInitEvent>(OnMapInit);
    }

    private void OnMapInit(Entity<StagedThresholdComponent> ent, ref MapInitEvent args)
    {
        foreach (var key in ent.Comp.StagedThresholds.Keys)
            ChangeCurrentValue(ent.AsNullable(), 0f, key);
    }

    private void CheckThresholds(Entity<StagedThresholdComponent> ent, string key)
    {
        if (!ent.Comp.StagedThresholds.TryGetValue(key, out var data))
            return;

        if (!ent.Comp.CurrentValues.TryGetValue(key, out var currentValue))
            return;

        ProtoId<StagedThresholdPrototype>? highestThreshold = null;
        foreach (var (value, threshold) in data.Thresholds)
        {
            if (currentValue < value)
                break;

            highestThreshold = threshold;
        }

        ChangeCurrentThreshold(ent, highestThreshold, key);
    }

    private void ChangeCurrentThreshold(Entity<StagedThresholdComponent> ent, ProtoId<StagedThresholdPrototype>? newThreshold, string key)
    {
        ProtoId<StagedThresholdPrototype>? oldThreshold = null;
        if (ent.Comp.CurrentThresholds.TryGetValue(key, out var previousThreshold))
            oldThreshold = previousThreshold;

        if (oldThreshold == newThreshold)
            return;

        if (newThreshold is { } threshold)
            ent.Comp.CurrentThresholds[key] = threshold;
        else
            ent.Comp.CurrentThresholds.Remove(key);

        var ev = new CurrentThresholdChangedEvent(newThreshold, oldThreshold, key);
        RaiseLocalEvent(ent, ref ev);
        Dirty(ent);
    }
}

using System.Linq;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

public sealed partial class StagedThresholdSystem : EntitySystem
{
    private void CheckThresholds(Entity<StagedThresholdComponent> ent, string key)
    {
        if (!ent.Comp.StagedThresholds.TryGetValue(key, out var thresholds))
            return;

        if (!ent.Comp.CurrentValues.TryGetValue(key, out var currentValue))
            return;

        foreach (var (value, threshold) in thresholds.Reverse())
        {
            if (currentValue < value)
                continue;

            ChangeCurrentThreshold(ent, threshold, key);
            break;
        }
    }

    private void ChangeCurrentThreshold(Entity<StagedThresholdComponent> ent, ProtoId<StagedThresholdPrototype> newThreshold, string key)
    {
        if (!ent.Comp.CurrentStagedThresholds.TryGetValue(key, out var previousThreshold))
            return;

        if (previousThreshold == newThreshold)
            return;

        var oldThreshold = previousThreshold;
        ent.Comp.CurrentStagedThresholds[key] = newThreshold;

        var ev = new StagedThresholdChangedEvent(newThreshold, oldThreshold, key);
        RaiseLocalEvent(ent, ref ev);
        Dirty(ent);
    }
}

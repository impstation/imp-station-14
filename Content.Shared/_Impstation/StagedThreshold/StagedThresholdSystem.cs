using System.Linq;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold;

public abstract partial class StagedThresholdSystem<T> : EntitySystem where T : BaseXThresholdComponent
{
    private void CheckThresholds(Entity<T> ent)
    {
        foreach (var (value, threshold) in ent.Comp.StagedThresholds.Reverse())
        {
            if (ent.Comp.CurrentValue < value)
                continue;

            ChangeCurrentThreshold(ent, threshold);
            break;
        }
    }

    private void ChangeCurrentThreshold(Entity<T> ent, ProtoId<StagedThresholdPrototype> newThreshold)
    {
        if (ent.Comp.CurrentStagedThreshold == newThreshold)
            return;

        var oldThreshold = ent.Comp.CurrentStagedThreshold;
        ent.Comp.CurrentStagedThreshold = newThreshold;

        var ev = new StagedThresholdChangedEvent(newThreshold, oldThreshold, ent.Comp.KeyOut);
        RaiseLocalEvent(ent, ref ev);
        Dirty(ent);
    }
}

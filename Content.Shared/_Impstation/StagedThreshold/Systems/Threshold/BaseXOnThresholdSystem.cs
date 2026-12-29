using Content.Shared._Impstation.StagedThreshold.Components;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public abstract class BaseXOnThresholdSystem<T> : EntitySystem where T : BaseXOnStagedThresholdComponent
{
    [Dependency] protected readonly StagedThresholdSystem StagedThreshold = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<T, CurrentThresholdChangedEvent>(OnCurrentThresholdChanged);
    }

    private void OnCurrentThresholdChanged(Entity<T> ent, ref CurrentThresholdChangedEvent args)
    {
        if (!ent.Comp.KeysIn.Contains(args.Key))
            return;

        OnThresholdChanged(ent, ref args);
    }

    protected abstract void OnThresholdChanged(Entity<T> ent, ref CurrentThresholdChangedEvent args);
}

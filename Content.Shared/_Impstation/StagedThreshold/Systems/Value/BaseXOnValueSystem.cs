using Content.Shared._Impstation.StagedThreshold.Components;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public abstract class BaseXOnValueSystem<T> : EntitySystem where T : BaseXOnStagedThresholdComponent
{
    [Dependency] protected readonly StagedThresholdSystem StagedThreshold = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<T, StagedThresholdValueChangedEvent>(OnStagedThresholdValueChanged);
    }

    private void OnStagedThresholdValueChanged(Entity<T> ent, ref StagedThresholdValueChangedEvent args)
    {
        if (!ent.Comp.Keys.Contains(args.Key))
            return;

        OnValueChanged(ent, ref args);
    }

    protected abstract void OnValueChanged(Entity<T> ent, ref StagedThresholdValueChangedEvent args);
}

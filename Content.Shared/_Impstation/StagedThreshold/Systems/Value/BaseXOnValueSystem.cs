using Content.Shared._Impstation.StagedThreshold.Components;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public abstract class BaseXOnValueSystem<T> : EntitySystem where T : BaseXOnStagedThresholdComponent
{
    [Dependency] protected readonly StagedThresholdSystem StagedThreshold = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<T, CurrentValueChangedEvent>(OnCurrentValueChanged);
    }

    private void OnCurrentValueChanged(Entity<T> ent, ref CurrentValueChangedEvent args)
    {
        if (!ent.Comp.KeysIn.Contains(args.Key))
            return;

        OnValueChanged(ent, ref args);
    }

    protected abstract void OnValueChanged(Entity<T> ent, ref CurrentValueChangedEvent args);
}

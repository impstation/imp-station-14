using Content.Shared.StepTrigger.Systems;

namespace Content.Shared._Impstation.Spreader;

public abstract partial class SharedCrystalMassSystem : EntitySystem
{
    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<CrystalMassComponent, StepTriggerAttemptEvent>(OnStepTriggerAttempt);
    }

    private void OnStepTriggerAttempt(Entity<CrystalMassComponent> ent, ref StepTriggerAttemptEvent args)
    {
        args.Continue = true;
    }
}

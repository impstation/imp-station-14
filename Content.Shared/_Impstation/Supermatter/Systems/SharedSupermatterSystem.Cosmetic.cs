using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Vision.Components;
using Robust.Shared.Audio.Systems;

namespace Content.Shared._Impstation.Supermatter.Systems;

public abstract partial class SharedSupermatterSystem
{
    [Dependency] protected readonly SharedAppearanceSystem Appearance = default!;
    [Dependency] protected readonly SharedAudioSystem Audio = default!;
    protected EntityQuery<AppearanceComponent> AppearanceQuery;
    protected EntityQuery<PsychologicalSoothingReceiverComponent> PsyReceiversQuery;

    /// <summary>
    /// Initializes the system's cosmetic-related fields and events.
    /// </summary>
    protected void InitializeCosmetic()
    {
        AppearanceQuery = GetEntityQuery<AppearanceComponent>();
        PsyReceiversQuery = GetEntityQuery<PsychologicalSoothingReceiverComponent>();

        SubscribeLocalEvent<SupermatterComponent, PsychologicalSoothingChanged>(OnPsychologicalSoothingChanged);
    }

    protected void UpdateAppearanceFromState(Entity<SupermatterComponent, AppearanceComponent?> ent)
    {
        if (!AppearanceQuery.Resolve(ent, ref ent.Comp2, logMissing: false))
            return;

        var visual = SupermatterCrystalState.Normal;
        if (ent.Comp1.Damage > 0 && ent.Comp1.Damage > ent.Comp1.DamageArchived) // Damaged and not healing
        {
            visual = ent.Comp1.Status switch
            {
                SupermatterStatusType.Delaminating => SupermatterCrystalState.GlowDelam,
                >= SupermatterStatusType.Emergency => SupermatterCrystalState.GlowEmergency,
                _ => SupermatterCrystalState.Glow
            };
        }

        Appearance.SetData(ent, SupermatterVisuals.Crystal, visual, ent.Comp2);
    }

    private void OnPsychologicalSoothingChanged(Entity<SupermatterComponent> ent, ref PsychologicalSoothingChanged args)
    {
        if (!AppearanceQuery.TryComp(ent, out var appearance))
            return;

        if (PsyReceiversQuery.TryComp(ent, out var psyReceiver))
            Appearance.SetData(ent, SupermatterVisuals.Psy, psyReceiver.SoothedCurrent, appearance);
        else if (Appearance.TryGetData(ent, SupermatterVisuals.Psy, out _, appearance))
            Appearance.RemoveData(ent, SupermatterVisuals.Psy, appearance);
    }
}

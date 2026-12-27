using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Vision.Components;
using Content.Shared.Audio;
using Content.Shared.Speech;
using Robust.Shared.Audio.Systems;

namespace Content.Shared._Impstation.Supermatter.Systems;

public abstract partial class SharedSupermatterSystem
{
    [Dependency] protected readonly SharedAppearanceSystem Appearance = default!;
    [Dependency] protected readonly SharedAudioSystem Audio = default!;

    /// <summary>
    /// This is used for setting ambient sounds and volume.
    /// </summary>
    protected EntityQuery<AmbientSoundComponent> AmbientQuery;

    /// <summary>
    /// This is used for setting appearance data, such as psychological soothing or supermatter state.
    /// </summary>
    protected EntityQuery<AppearanceComponent> AppearanceQuery;

    /// <summary>
    /// This is used for speech sounds
    /// </summary>
    protected EntityQuery<SpeechComponent> SpeechQuery;

    /// <summary>
    /// Initializes the system's cosmetic-related fields and events.
    /// </summary>
    protected void InitializeCosmetic()
    {
        AmbientQuery = GetEntityQuery<AmbientSoundComponent>();
        AppearanceQuery = GetEntityQuery<AppearanceComponent>();
        SpeechQuery = GetEntityQuery<SpeechComponent>();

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

    protected void UpdateAppearanceFromPsychologicalSoothing(Entity<SupermatterComponent, AppearanceComponent?> ent)
    {
        if (!AppearanceQuery.Resolve(ent, ref ent.Comp2, logMissing: false))
            return;

        if (PsyReceiversQuery.TryComp(ent, out var psyReceiver))
            Appearance.SetData(ent, SupermatterVisuals.Psy, psyReceiver.SoothedCurrent, ent.Comp2);
        else if (Appearance.TryGetData(ent, SupermatterVisuals.Psy, out _, ent.Comp2))
            Appearance.RemoveData(ent, SupermatterVisuals.Psy, ent.Comp2);
    }

    private void OnPsychologicalSoothingChanged(Entity<SupermatterComponent> ent, ref PsychologicalSoothingChanged args)
    {
        UpdateAppearanceFromPsychologicalSoothing(ent);
    }
}

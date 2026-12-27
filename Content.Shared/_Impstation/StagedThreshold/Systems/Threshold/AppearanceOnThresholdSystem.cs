using Content.Shared._Impstation.StagedThreshold.Components.Threshold;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class AppearanceOnThresholdSystem : BaseXOnThresholdSystem<AppearanceOnThresholdComponent>
{
    [Dependency] private readonly SharedAppearanceSystem _appearance = default!;

    protected override void OnThresholdChanged(Entity<AppearanceOnThresholdComponent> ent, ref StagedThresholdChangedEvent args)
    {
        // protected void UpdateAppearanceFromState(Entity<SupermatterComponent, AppearanceComponent?> ent)
        // {
        //     if (!AppearanceQuery.Resolve(ent, ref ent.Comp2, logMissing: false))
        //         return;

        //     var visual = SupermatterCrystalState.Normal;
        //     if (ent.Comp1.Damage > 0 && ent.Comp1.Damage > ent.Comp1.DamageArchived) // Damaged and not healing
        //     {
        //         visual = ent.Comp1.Status switch
        //         {
        //             SupermatterStatusType.Delaminating => SupermatterCrystalState.GlowDelam,
        //             >= SupermatterStatusType.Emergency => SupermatterCrystalState.GlowEmergency,
        //             _ => SupermatterCrystalState.Glow
        //         };
        //     }

        //     Appearance.SetData(ent, SupermatterVisuals.Crystal, visual, ent.Comp2);
        // }

        // prob do something like mob thres damage visuals
        // _appearance.SetData(ent, SupermatterVisuals.Crystal, args.NewThreshold);
    }
}

using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class AppearanceOnThresholdSystem : BaseXOnThresholdSystem<AppearanceOnThresholdComponent>
{
    [Dependency] private readonly SharedAppearanceSystem _appearance = default!;

    protected override void OnThresholdChanged(Entity<AppearanceOnThresholdComponent> ent, ref StagedThresholdChangedEvent args)
    {
        _appearance.SetData(ent, StagedThresholdVisuals.VisualState, args.NewThreshold.Id);
    }
}

[Serializable, NetSerializable]
public enum StagedThresholdVisuals : byte
{
    VisualState,
}

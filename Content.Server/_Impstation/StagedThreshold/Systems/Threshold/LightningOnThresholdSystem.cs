using Content.Server.Lightning;
using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

namespace Content.Server._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class LightningOnThresholdSystem : BaseXOnThresholdSystem<LightningOnThresholdComponent>
{
    [Dependency] private readonly LightningSystem _lightning = default!;

    protected override void OnThresholdChanged(Entity<LightningOnThresholdComponent> ent, ref CurrentThresholdChangedEvent args)
    {
        // oughghgh
    }
}

using Content.Server.QB.Slasher;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server.QB.Slasher.Components;

/// <summary>
/// Stores timing and search settings for the Slasher final boss target-selection pass.
/// </summary>
[RegisterComponent, AutoGenerateComponentPause]
[Access(typeof(SlasherFinalChaseTargetSystem), typeof(SlasherFinalEntitySystem))]
public sealed partial class SlasherFinalChaseTargetComponent : Component
{
    /// <summary>
    /// Spatial query radius for finding nearby crew.
    /// </summary>
    [DataField]
    public float MaxSearchRange = 25f;

    /// <summary>
    /// How often to refresh the chase target.
    /// </summary>
    [DataField]
    public TimeSpan TargetPulsePeriod = TimeSpan.FromSeconds(0.5);

    /// <summary>
    /// Last time this entity refreshed its chase target. Managed by SlasherFinalChaseTargetSystem.
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    [Access(typeof(SlasherFinalChaseTargetSystem), typeof(SlasherFinalEntitySystem))]
    public TimeSpan LastPulseTime = default!;
}

using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server.QB.Slasher.Components;

/// <summary>
/// Tracks active Slasher shroud upkeep values while hidden.
/// This exists so the server can remember how much bleed the shroud is responsible for,
/// top that bleed back up while hidden, remove that same amount when the shroud ends,
/// and keep track of which of the paired shroud toggle actions is currently live.
/// </summary>
[RegisterComponent, Access(typeof(SlasherShroudActionSystem)), AutoGenerateComponentPause]
public sealed partial class SlasherShroudComponent : Component
{
    /// <summary>
    /// Currently active gain-shroud action entity while the user is visible.
    /// Exactly one of the paired shroud action references should be populated at a time.
    /// This is null while the user is already shrouded.
    /// </summary>
    [DataField]
    public EntityUid? ActiveGainShroudActionEntity;

    /// <summary>
    /// Currently active lose-shroud action entity while the user is hidden.
    /// This is null while the user is visible.
    /// </summary>
    [DataField]
    public EntityUid? ActiveLoseShroudActionEntity;

    /// <summary>
    /// Bleed added each upkeep tick while shrouded.
    /// </summary>
    [DataField]
    public float BleedAmount;

    /// <summary>
    /// Maximum fraction of max bleed the shroud is allowed to maintain.
    /// </summary>
    [DataField]
    public float BleedCapRatio;

    /// <summary>
    /// Total bleed currently attributed to the shroud and removed when it ends.
    /// </summary>
    [DataField]
    public float ShroudBleedApplied;

    /// <summary>
    /// Time between bleed upkeep ticks while hidden.
    /// </summary>
    [DataField]
    public TimeSpan BleedReapplyDelay;

    /// <summary>
    /// Next world time when the shroud should reapply bleed.
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextBleedTime;
}

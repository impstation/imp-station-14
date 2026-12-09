using Content.Shared.FixedPoint;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server.QB.Slasher.Components;

/// <summary>
/// Runtime healing state applied to victims currently hooked on a Slasher meathook.
/// Added on hook insertion and removed when the victim is unhooked or moved off the expected spike.
/// </summary>
[RegisterComponent, Access(typeof(SlasherMeatHookSystem)), AutoGenerateComponentPause]
public sealed partial class SlasherMeatHookHealingComponent : Component
{
    /// <summary>
    /// Hook entity currently responsible for this runtime healing state.
    /// Used to verify the victim is still attached to the expected hook before each tick.
    /// </summary>
    [DataField]
    public EntityUid Hook;

    /// <summary>Time between stabilization ticks while the victim is hooked.</summary>
    [DataField]
    public TimeSpan HealInterval;

    /// <summary>Game time of the next stabilization tick.</summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextHealTime;

    /// <summary>
    /// Maximum damage to heal each tick before blood stabilization is applied.
    /// </summary>
    [DataField]
    public FixedPoint2 HealPerTick;

    /// <summary>
    /// Stop healing once the victim reaches this total damage floor.
    /// </summary>
    [DataField]
    public FixedPoint2 TargetDamage;

    /// <summary>Blood level the hook tries to maintain while the victim is attached.</summary>
    [DataField]
    public float TargetBloodLevel;
}

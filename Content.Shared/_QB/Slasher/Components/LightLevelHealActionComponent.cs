namespace Content.Shared.QB.Slasher.Components;

/// <summary>
/// Dark-heal config.
/// </summary>
[RegisterComponent]
public sealed partial class LightLevelHealActionComponent : Component
{
    /// <summary>
    /// Total healing applied when the action succeeds.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float HealAmount = 50f;

    /// <summary>
    /// Maximum luminance that still allows healing.
    /// The server checks luminance <= threshold.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float AmbientDarkThreshold = 0.5f;

    /// <summary>
    /// Bleed delta applied on a successful dark heal.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float BleedClosureAmount = -1000f;
}

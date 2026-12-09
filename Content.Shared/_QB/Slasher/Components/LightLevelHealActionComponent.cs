using Robust.Shared.Prototypes;
using Content.Shared.Damage.Prototypes;

namespace Content.Shared.QB.Slasher.Components;

/// <summary>
/// Dark-heal config.
/// </summary>
[RegisterComponent]
public sealed partial class LightLevelHealActionComponent : Component
{
    /// <summary>
    /// Damage groups healed by this action.
    /// </summary>
    [DataField]
    public List<ProtoId<DamageGroupPrototype>> HealedDamageGroups = new()
    {
        "Brute",
        "Burn",
        "Toxin",
        "Airloss",
        "Radiation",
    };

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

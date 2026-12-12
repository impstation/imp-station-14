using Robust.Shared.GameStates;

namespace Content.Shared._MACRO.CombatMode;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState] // QB edit
public sealed partial class CombatModeSprintComponent : Component
{
    [DataField, AutoNetworkedField] // QB edit
    public float SprintCoefficient = 1.5f;

    [DataField, AutoNetworkedField] // QB edit
    public bool DoImpactDamage;

    [DataField, AutoNetworkedField] // QB edit
    public LocId? BeginCombatMessage = null;
    [DataField, AutoNetworkedField] // QB edit
    public LocId? EndCombatMessage = null;

    /// <summary>
    /// Settings for impact damage, if applicable.
    /// </summary>
    [DataField, AutoNetworkedField] // QB edit
    public float MinimumSpeed = 3f;
    [DataField, AutoNetworkedField] // QB edit
    public float StunSeconds = 3f;
    [DataField, AutoNetworkedField] // QB edit
    public float DamageCooldown = 2f;
    [DataField, AutoNetworkedField] // QB edit
    public float SpeedDamage = 1f;


    /// <summary>
    /// Defaults to reset to for impact damage. I would personally rather derive these in the code, but this is how SkatesComponent does it.
    /// </summary>
    [ViewVariables]
    public float DefaultMinimumSpeed = 20f;
    [ViewVariables]
    public float DefaultStunSeconds = 1f;
    [ViewVariables]
    public float DefaultDamageCooldown = 2f;
    [ViewVariables]
    public float DefaultSpeedDamage = 0.5f;
}

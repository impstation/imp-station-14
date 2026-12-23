using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.DoAfterModifier;

[RegisterComponent, NetworkedComponent]
public sealed partial class DoAfterModifierComponent : Component
{
    /// <summary>
    /// The multiplier that will be applied to the doafter delay.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float DoAfterMultiplier = 0.75f;
}

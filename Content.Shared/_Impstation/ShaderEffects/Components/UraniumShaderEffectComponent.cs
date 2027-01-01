namespace Content.Shared._Impstation.ShaderEffects.Components;

/// <summary>
///     Exists to allow the Uranium Shader to be a toggle
/// </summary>
[RegisterComponent]
public sealed partial class UraniumShaderEffectComponent : Component
{
    /// <summary>
    ///     The shader we are using.
    /// </summary>
    [DataField]
    public string Shader = "Uranium";
}

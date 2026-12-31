namespace Content.Shared._Impstation.ShaderEffects.Components;

/// <summary>
///     Exists to allow an entity Post Shader to be a toggle
/// </summary>
[RegisterComponent]
public sealed partial class ToggleableShaderComponent : Component
{
    /// <summary>
    ///     The shader we are using.
    /// </summary>
    [DataField]
    public string Shader = "";

    /// <summary>
    ///     The CVar that will toggle the shader.
    /// </summary>
    [DataField]
    public string CVar = "";

    [DataField]
    public string TargetLayer = "base";
}

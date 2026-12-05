namespace Content.Server._Impstation.GameTicking.Rules;


/// <summary>
///     Gamerule that starts various effects on a heretic ascension
/// </summary>
/// TODO: refactor this to be only the cobalt alert change once the flickering lights event is in from the supermatter refactor PR
[RegisterComponent, Access(typeof(AscensionRuleSystem))]
public sealed partial class AscensionRuleComponent : Component
{
    /// <summary>
    /// percentage of lights that will flicker upon ascension
    /// </summary>
    [DataField]
    public float LightFlickerChance = 0.33f;
}

namespace Content.Shared._Impstation.AnimalHusbandry.Components;

[RegisterComponent]
public sealed partial class DecayAnimalMoodModifierComponent : Component
{
    /// <summary>
    ///     How long this mood modifier will remain for.
    /// </summary>
    [DataField]
    public TimeSpan Duration = TimeSpan.FromSeconds(30);

    /// <summary>
    ///     How long the modifier has left.
    /// </summary>
    public TimeSpan TimeLeft = TimeSpan.Zero;
}

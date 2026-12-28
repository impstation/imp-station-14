using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.AnimalHusbandry.Prototypes.Moods;

/// <summary>
///     Used for organising <see cref="MoodModifierPrototype"/>'s for use by the mood system.
/// </summary>
[Prototype]
public sealed partial class MoodModifierCategoryPrototype : IPrototype
{
    /// <summary>
    ///     ID of our category
    /// </summary>
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>
    ///     If moods from this category can go together. <br/>
    ///     Anytime you add a mood from a Mutually Exclusive category the new mood will overwrite the other.
    /// </summary>
    [DataField]
    public bool MutuallyExclusive = false;
}

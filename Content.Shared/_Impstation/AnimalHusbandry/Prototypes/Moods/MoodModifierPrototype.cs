using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.AnimalHusbandry.Prototypes.Moods;

[Prototype]
public sealed partial class MoodModifierPrototype : IPrototype
{
    /// <summary>
    ///     ID of our mood modifier
    /// </summary>
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>
    ///     The category this modifier falls under.
    /// </summary>
    [DataField]
    public ProtoId<MoodModifierCategoryPrototype> Category;

    /// <summary>
    ///     The localized description of our effect.
    /// </summary>
    public string Description => Loc.GetString($"animal-mood-modifier-{ID}");

    /// <summary>
    ///     How much this will shift the entity's mood.
    /// </summary>
    [DataField(required: true)]
    public float MoodAdjust;

    /// <summary>
    ///     Decides if this modifier will be removed after a time period.
    /// </summary>
    [DataField]
    public bool Decay = false;

    /// <summary>
    ///     How long this modifier will last.
    /// </summary>
    [DataField]
    public TimeSpan Duration = TimeSpan.FromDays(1);

    [ViewVariables]
    public TimeSpan DurationLeft = TimeSpan.Zero;
}

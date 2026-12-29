using Content.Shared._Impstation.AnimalHusbandry.Prototypes.Moods;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.AnimalHusbandry.Components;

/// <summary>
///     Used by Mood Modifier entities to carry the stats + timer.
/// </summary>
[RegisterComponent]
public sealed partial class AnimalMoodModifierComponent : Component
{
    /// <summary>
    ///     The name assigned to this modifier when added to the entity.
    /// </summary>
    public string AssignedName = "";

    /// <summary>
    ///     The entity we are attached to.
    /// </summary>
    public Entity<AnimalMoodComponent>? AttachedTo;

    /// <summary>
    ///     The text that will be displayed when examining the animal. <br/>
    ///     Leave blank for it to not display.
    /// </summary>
    [DataField]
    public string ExamineText = "";

    /// <summary>
    ///     The description for this mood modifier. <br/>
    ///     This will be seen in animal analyzers.
    /// </summary>
    [DataField]
    public string Description = "";

    /// <summary>
    ///     The category this modifier falls within.
    /// </summary>
    [DataField]
    public ProtoId<MoodModifierCategoryPrototype> Category;

    /// <summary>
    ///     The amount this modifier will adjust the mood by.
    /// </summary>
    [DataField]
    public float MoodAdjust = 10;
}

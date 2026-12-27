using Content.Shared._Impstation.AnimalHusbandry.Components;

namespace Content.Shared._Impstation.AnimalHusbandry.Events;

/// <summary>
///     Called when an animals mood is changed by the <see cref="AnimalMoodSystem"/>
/// </summary>
/// <param name="animal">The animal whose mood changed.</param>
/// <param name="oldMood">Their old mood.</param>
/// <param name="newMood">Their new mood.</param>
[ByRefEvent]
public record struct AnimalMoodChangeEvent(
    EntityUid animal,
    MoodState oldMood,
    MoodState newMood);

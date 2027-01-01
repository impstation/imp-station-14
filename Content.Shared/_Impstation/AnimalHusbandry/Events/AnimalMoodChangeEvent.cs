using Content.Shared._Impstation.AnimalHusbandry.Components;
using Content.Shared._Impstation.AnimalHusbandry.Prototypes.Moods;
using Robust.Shared.Prototypes;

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

/// <summary>
///     Called when attempting to add a mood modifier to an animal.
/// </summary>
/// <param name="modifier">The modifier we're attempting to add.</param>
/// <param name="cancelled">If we should cancel adding the modifier.</param>
[ByRefEvent]
public record struct AnimalMoodModifyAttemptEvent(
    Entity<AnimalMoodModifierComponent> modifier,
    bool cancelled = false);

/// <summary>
///     Called when an animals mood gets a new modifier.
/// </summary>
/// <param name="modifier">The modifier that was applied or removed.</param>
/// <param name="newModifier">If this modifier was just added or removed.</param>
/// <param name="scoreChange">The amount the animals mood score changed by.</param>
[ByRefEvent]
public record struct AnimalMoodModifiedEvent(
    Entity<AnimalMoodModifierComponent> modifier,
    bool newModifier,
    float scoreChange);

/// <summary>
///     Called by Entity Systems to request the <see cref="AnimalMoodSystem"/> to add a new modifier to an animals mood.
/// </summary>
/// <param name="modifier">The modifier we want to add.</param>
/// <param name="added">If the modifier was applied.</param>
[ByRefEvent]
public record struct RequestMoodModifierEvent(EntProtoId? modifier, bool added = false);

/// <summary>
///     Called by Entity Systems to request the <see cref="AnimalMoodSystem"/> to remove a modifier from an animals mood.
/// </summary>
/// <param name="modifier">The modifier we want to remove.</param>
/// <param name="added">If the modifier was removed.</param>
[ByRefEvent]
public record struct RequestRemoveMoodModifierEvent(EntProtoId? modifier, bool removed = false);

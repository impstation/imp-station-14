using System.Diagnostics.CodeAnalysis;
using Content.Shared._Impstation.AnimalHusbandry.Components;
using Content.Shared.Examine;
using Content.Shared.IdentityManagement;

namespace Content.Shared._Impstation.AnimalHusbandry.EntitySystems;

public abstract partial class SharedAnimalMoodSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AnimalMoodComponent, ExaminedEvent>(OnExamined);
    }

    /// <summary>
    ///     Called when examining an animal. This puts a localized version of their mood in their examine box.
    /// </summary>
    /// <param name="entity">The animal being examined.</param>
    /// <param name="args">Our event.</param>
    private void OnExamined(Entity<AnimalMoodComponent> entity, ref ExaminedEvent args)
    {
        if (!args.IsInDetailsRange ||
            !entity.Comp.Moods.TryGetValue(entity.Comp.CurrentMood, out var moodState))
            return;

        var identity = Identity.Entity(entity, EntityManager);

        args.PushMarkup(Loc.GetString(moodState.Locale, ("entity", identity)));
    }

    /// <summary>
    ///     Attempts to get the current mood of the animal.
    /// </summary>
    /// <param name="animal">The animal we're checking.</param>
    /// <param name="mood">The output mood.</param>
    /// <returns>True on success and returns the mood through <paramref name="mood"/><br/></returns>
    /// <returns>False on failure and returns null through <paramref name="mood"/></returns>
    public bool TryGetAnimalMood(EntityUid animal, [NotNullWhen(true)] out MoodState? mood)
    {
        mood = null;

        if (!TryComp<AnimalMoodComponent>(animal, out var moodComp))
            return false;

        mood = moodComp.CurrentMood;

        return true;
    }
}

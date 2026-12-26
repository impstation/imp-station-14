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
    ///     Called when examining an animal.
    /// </summary>
    /// <param name="entity">The animal being examined.</param>
    /// <param name="args">Our event.</param>
    private void OnExamined(Entity<AnimalMoodComponent> entity, ref ExaminedEvent args)
    {
        if (!args.IsInDetailsRange ||
            !entity.Comp.MoodLocals.TryGetValue(entity.Comp.CurrentMood, out var moodState))
            return;

        var identity = Identity.Entity(entity, EntityManager);

        args.PushMarkup(Loc.GetString(moodState, ("entity", identity)));
    }
}

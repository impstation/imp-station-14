using Content.Shared._Impstation.AnimalHusbandry.Events;
using Content.Shared._Impstation.AnimalHusbandry.MoodReacts.Components;

namespace Content.Server._Impstation.AnimalHusbandry.EntitySystems.MoodReacts;

public sealed class MoodReactBreedSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<MoodReactOnBreedComponent, AnimalBreedCompletionEvent>(OnFinishBreeding);
    }

    /// <summary>
    ///     Called when an animal finishes breeding and then adjusts their mood.
    /// </summary>
    /// <param name="entity">The animal.</param>
    /// <param name="args">Our event.</param>
    private void OnFinishBreeding(Entity<MoodReactOnBreedComponent> entity, ref AnimalBreedCompletionEvent args)
    {
        var ev = new RequestMoodModifierEvent(entity.Comp.MoodModifier);
        RaiseLocalEvent(entity, ref ev);
    }
}

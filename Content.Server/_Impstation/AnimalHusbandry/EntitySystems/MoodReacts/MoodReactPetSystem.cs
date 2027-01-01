using Content.Server.Construction.Completions;
using Content.Shared._Impstation.AnimalHusbandry.Components;
using Content.Shared._Impstation.AnimalHusbandry.Events;
using Content.Shared._Impstation.AnimalHusbandry.MoodReacts.Components;
using Content.Shared.Interaction.Events;

namespace Content.Server._Impstation.AnimalHusbandry.EntitySystems.MoodReacts;

public sealed class MoodReactPetSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<MoodReactOnPetComponent, InteractionSuccessEvent>(OnInteractSuccess);
    }

    /// <summary>
    ///     Called when an animal is successfully pet and then adjusts their mood.
    /// </summary>
    /// <param name="entity">The animal.</param>
    /// <param name="args">Our event.</param>
    private void OnInteractSuccess(Entity<MoodReactOnPetComponent> entity, ref InteractionSuccessEvent args)
    {
        var ev = new RequestMoodModifierEvent(entity.Comp.MoodModifier);
        RaiseLocalEvent(entity, ref ev);
    }
}

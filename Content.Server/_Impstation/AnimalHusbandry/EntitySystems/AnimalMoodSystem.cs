using Content.Shared._Impstation.AnimalHusbandry.Components;
using Content.Shared._Impstation.AnimalHusbandry.EntitySystems;
using Content.Shared._Impstation.AnimalHusbandry.Events;
using Content.Shared._Impstation.AnimalHusbandry.Prototypes.Moods;
using Content.Shared._Impstation.CCVar;
using Content.Shared.Interaction;
using Content.Shared.Interaction.Events;
using Robust.Shared.Configuration;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._Impstation.AnimalHusbandry.EntitySystems;

public sealed partial class AnimalMoodSystem : SharedAnimalMoodSystem
{
    [Dependency] private readonly IConfigurationManager _config = default!;
    [Dependency] private readonly IGameTiming _time = default!;

    private TimeSpan _lastUpdated = TimeSpan.Zero;
    private TimeSpan _updateRate = TimeSpan.FromSeconds(1.0f);

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AnimalMoodComponent, InteractHandEvent>(OnInteract);
        SubscribeLocalEvent<AnimalMoodComponent, InteractionSuccessEvent>(OnInteractSuccess);
        SubscribeLocalEvent<AnimalMoodComponent, AnimalBreedCompletionEvent>(OnFinishBreeding);

        Subs.CVar(_config,
            ImpCCVars.AnimalMoodDecayUpdateInterval,
            value => _updateRate = TimeSpan.FromSeconds(value),
            invokeImmediately: true);
    }

    /// <summary>
    ///     Loop through all the entities with an <see cref="AnimalMoodComponent"/> and decay their mood. <br/>
    ///     How frequently this happens if set in <see cref="ImpCCVars.AnimalMoodDecayUpdateInterval"/>
    /// </summary>
    /// <remarks>While the CVar is 15 seconds by default, if you're an admin and want to make your ranchers lives miserable you can set it to 1!</remarks>
    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_time.CurTime < _lastUpdated + _updateRate)
            return;

        var growthTime = _time.CurTime - _lastUpdated;
        _lastUpdated = _time.CurTime;

        var moodQuery = EntityQueryEnumerator<AnimalMoodComponent>();
        while (moodQuery.MoveNext(out var uid, out var animal))
        {
            if (animal.MoodScore <= 0)
            {
                animal.MoodScore = 0;
                continue;
            }

            animal.MoodScore -= animal.MoodDecayRate;
            animal.CurrentMood = GetNewMood((uid, animal));
        }
    }

    /// <summary>
    ///     Figures out what <seealso cref="AnimalMoodComponent.CurrentMood"/> the animal is feeling from their <seealso cref="AnimalMoodComponent.MoodScore"/>.
    /// </summary>
    /// <param name="entity">The animal we're checking.</param>
    /// <returns>A new <seealso cref="MoodState"/>.</returns>
    private MoodState GetNewMood(Entity<AnimalMoodComponent> entity)
    {
        var oldMood = entity.Comp.CurrentMood;
        var currentThreshold = MoodState.Elated;

        foreach (var threshold in entity.Comp.MoodThresholds)
        {
            if(entity.Comp.MoodScore <= threshold.Value &&
               threshold.Value < entity.Comp.MoodThresholds[currentThreshold])
                currentThreshold = threshold.Key;
        }

        if (oldMood != currentThreshold)
        {
            var ev = new AnimalMoodChangeEvent(
                entity.Comp.Owner,
                oldMood,
                currentThreshold);
            RaiseLocalEvent(entity, ref ev);
        }

        return currentThreshold;
    }

    /// <summary>
    ///     Adjusts the mood score of the animal and clamps it between 0 and <see cref="AnimalMoodComponent.MoodScoreCap"/>.
    /// </summary>
    /// <param name="entity">The entity whose mood we're adjusting.</param>
    /// <param name="adjustment">How much we're adjusting by.</param>
    private void AdjustMood(Entity<AnimalMoodComponent> entity, float adjustment)
    {
        entity.Comp.MoodScore += adjustment;
        entity.Comp.MoodScore = Math.Clamp(entity.Comp.MoodScore, 0.0f, entity.Comp.MoodScoreCap);
        entity.Comp.CurrentMood = GetNewMood(entity);
    }

    private void OnInteract(Entity<AnimalMoodComponent> entity, ref InteractHandEvent args)
    {

    }

    /// <summary>
    ///     Called when an animal is successfully pet and then adjusts their mood.
    /// </summary>
    /// <param name="entity">The animal.</param>
    /// <param name="args">Our event.</param>
    private void OnInteractSuccess(Entity<AnimalMoodComponent> entity, ref InteractionSuccessEvent args)
    {
        AdjustMood(entity, entity.Comp.MoodGainOnPet);
    }

    /// <summary>
    ///     Called when an animal finishes breeding and then adjusts their mood.
    /// </summary>
    /// <param name="entity">The animal.</param>
    /// <param name="args">Our event.</param>
    private void OnFinishBreeding(Entity<AnimalMoodComponent> entity, ref AnimalBreedCompletionEvent args)
    {
        AdjustMood(entity, entity.Comp.MoodGainedOnBreed);
    }

    private void AddMoodModifier(Entity<AnimalMoodComponent> entity, ProtoId<MoodModifierPrototype> modifier)
    {

    }
}

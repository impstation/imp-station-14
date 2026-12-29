using System.Linq;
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
    [Dependency] private readonly IPrototypeManager _proto = default!;
    [Dependency] private readonly IGameTiming _time = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    private ISawmill _sawmill = default!;

    private TimeSpan _lastUpdated = TimeSpan.Zero;
    private TimeSpan _updateRate = TimeSpan.FromSeconds(1.0f);

    public override void Initialize()
    {
        base.Initialize();

        _sawmill = Logger.GetSawmill("rancher");

        SubscribeLocalEvent<AnimalMoodComponent, InteractionSuccessEvent>(OnInteractSuccess);
        SubscribeLocalEvent<AnimalMoodComponent, AnimalBreedCompletionEvent>(OnFinishBreeding);
        SubscribeLocalEvent<AnimalMoodComponent, RequestMoodModifierEvent>(TryAddNewMoodModifier);
        SubscribeLocalEvent<AnimalMoodComponent, RequestRemoveMoodModifierEvent>(TryRemoveMoodModifier);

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
            foreach (var modifier in animal.ActiveModifiers)
            {
                if (modifier.Value.Decay)
                    modifier.Value.DurationLeft -= growthTime;

                if(modifier.Value.DurationLeft <= TimeSpan.Zero)
                    RemoveMoodModifier((uid, animal), modifier.Value);
            }
        }
    }

    /// <summary>
    ///     Attempts to add a mood modifier to an animal.
    /// </summary>
    /// <param name="entity">The animal whose mood we're changing.</param>
    /// <param name="args">The event containing the new modifier.</param>
    private void TryAddNewMoodModifier(Entity<AnimalMoodComponent> entity, ref RequestMoodModifierEvent args)
    {
        if (!_proto.TryIndex<MoodModifierPrototype>(args.modifier.Id, out var modifier))
        {
            _sawmill.Error("Mood modifier prototype not found: " + args.modifier.Id);
            args.added = false;
            return;
        }

        var attemptEvent = new AnimalMoodModifyAttemptEvent(modifier);
        RaiseLocalEvent(entity, ref attemptEvent);

        if (attemptEvent.cancelled ||
            entity.Comp.ActiveModifiers.ContainsKey(modifier.ID))
        {
            args.added = false;
            return;
        }

        args.added = true;
        AddMoodModifier(entity, modifier);
    }

    /// <summary>
    ///     Adds a new mood modifier to an animal.
    /// </summary>
    /// <param name="entity">The animal whose mood we're changing.</param>
    /// <param name="mood">The modifier.</param>
    private void AddMoodModifier(Entity<AnimalMoodComponent> entity, MoodModifierPrototype mood)
    {
        var ev = new AnimalMoodModifiedEvent(mood, true, mood.MoodAdjust);
        RaiseLocalEvent(entity, ref ev);

        if (mood.MoodAdjust == 0 && entity.Comp.NeutralReaction != null)
            Spawn(entity.Comp.NeutralReaction, _transform.GetMapCoordinates(entity));
        else if (mood.MoodAdjust < 0 && entity.Comp.SadReaction != null)
            Spawn(entity.Comp.SadReaction, _transform.GetMapCoordinates(entity));
        else if (mood.MoodAdjust > 0 && entity.Comp.HappyReaction != null)
            Spawn(entity.Comp.HappyReaction, _transform.GetMapCoordinates(entity));

        entity.Comp.ActiveModifiers.Add(mood.ID, mood);
        CalculateMoodRating(entity);
    }

    /// <summary>
    ///     Attempts to remove a mood modifier from an animal.
    /// </summary>
    /// <param name="entity">The animal whose mood we're changing.</param>
    /// <param name="args">The event containing the old modifier.</param>
    private void TryRemoveMoodModifier(Entity<AnimalMoodComponent> entity, ref RequestRemoveMoodModifierEvent args)
    {
        if (!_proto.TryIndex<MoodModifierPrototype>(args.modifier.Id, out var modifier))
        {
            _sawmill.Error("Mood modifier prototype not found: " + args.modifier.Id);
            args.removed = false;
            return;
        }

        var attemptEvent = new AnimalMoodModifyAttemptEvent(modifier);
        RaiseLocalEvent(entity, ref attemptEvent);

        if (attemptEvent.cancelled ||
            !entity.Comp.ActiveModifiers.ContainsKey(modifier.ID))
        {
            args.removed = false;
            return;
        }

        args.removed = true;
        RemoveMoodModifier(entity, modifier);
    }

    /// <summary>
    ///     Removes a mood modifier from an animal.
    /// </summary>
    /// <param name="entity">The animal whose mood we're changing.</param>
    /// <param name="mood">The modifier.</param>
    private void RemoveMoodModifier(Entity<AnimalMoodComponent> entity, MoodModifierPrototype mood)
    {
        var ev = new AnimalMoodModifiedEvent(mood, true, mood.MoodAdjust);
        RaiseLocalEvent(entity, ref ev);

        entity.Comp.ActiveModifiers.Remove(mood.ID);
        CalculateMoodRating(entity);
    }

    /// <summary>
    ///     Recalculates the mood score of the entity.
    /// </summary>
    /// <param name="entity">The entity whose mood we're changing.</param>
    private void CalculateMoodRating(Entity<AnimalMoodComponent> entity)
    {
        var finalScore = 0.0f;
        foreach (var modifier in entity.Comp.ActiveModifiers)
        {
            finalScore += modifier.Value.MoodAdjust;
        }

        entity.Comp.MoodScore = finalScore;
        entity.Comp.CurrentMood = GetNewMood(entity);
    }

    /// <summary>
    ///     Figures out what <seealso cref="AnimalMoodComponent.CurrentMood"/> the animal is feeling from their <seealso cref="AnimalMoodComponent.MoodScore"/>.
    /// </summary>
    /// <param name="entity">The animal we're checking.</param>
    /// <returns>The new <seealso cref="MoodState"/>.</returns>
    private MoodState GetNewMood(Entity<AnimalMoodComponent> entity)
    {
        var oldMood = entity.Comp.CurrentMood;
        var currentThreshold =
            entity.Comp.MoodThresholds.Where(x => entity.Comp.MoodScore >= x.Value)
                .MaxBy(x => x.Value)
                .Key;

        if (oldMood != currentThreshold)
        {
            var ev = new AnimalMoodChangeEvent(
                entity.Comp.Owner,
                oldMood,
                currentThreshold);
            RaiseLocalEvent(entity, ref ev);

            if (entity.Comp.Moods.TryGetValue(currentThreshold, out var threshold) &&
                threshold.Popup != null)
                Spawn(threshold.Popup, _transform.GetMapCoordinates(entity));
        }

        return currentThreshold;
    }

    /// <summary>
    ///     Called when an animal is successfully pet and then adjusts their mood.
    /// </summary>
    /// <param name="entity">The animal.</param>
    /// <param name="args">Our event.</param>
    private void OnInteractSuccess(Entity<AnimalMoodComponent> entity, ref InteractionSuccessEvent args)
    {
        var ev = new RequestMoodModifierEvent(entity.Comp.MoodGainOnPet);
        RaiseLocalEvent(entity, ref ev);
    }

    /// <summary>
    ///     Called when an animal finishes breeding and then adjusts their mood.
    /// </summary>
    /// <param name="entity">The animal.</param>
    /// <param name="args">Our event.</param>
    private void OnFinishBreeding(Entity<AnimalMoodComponent> entity, ref AnimalBreedCompletionEvent args)
    {
        var ev = new RequestMoodModifierEvent(entity.Comp.MoodGainedOnBreed);
        RaiseLocalEvent(entity, ref ev);
    }
}

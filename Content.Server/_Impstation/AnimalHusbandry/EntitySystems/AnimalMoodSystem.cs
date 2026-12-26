using Content.Shared._Impstation.AnimalHusbandry.Components;
using Content.Shared._Impstation.AnimalHusbandry.EntitySystems;
using Content.Shared._Impstation.CCVar;
using Content.Shared.Interaction;
using Robust.Shared.Configuration;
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
        SubscribeLocalEvent<AnimalMoodComponent, InteractHandEvent>(OnInteract);

        Subs.CVar(_config,
            ImpCCVars.AnimalMoodDecayUpdateInterval,
            value => _updateRate = TimeSpan.FromSeconds(value),
            invokeImmediately: true);
    }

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

    private MoodState GetNewMood(Entity<AnimalMoodComponent> entity)
    {
        var currentThreshold = MoodState.Elated;

        foreach (var threshold in entity.Comp.MoodThresholds)
        {
            if(entity.Comp.MoodScore < threshold.Value &&
               threshold.Value < entity.Comp.MoodThresholds[currentThreshold])
                currentThreshold = threshold.Key;
        }

        return currentThreshold;
    }

    public void OnInteract(Entity<AnimalMoodComponent> entity, ref InteractHandEvent args)
    {
        
    }
}

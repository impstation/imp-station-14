using System.Linq;
using Content.Server._Impstation.StationEvents.Components;
using Content.Server._Impstation.StrangeMoods;
using Content.Server.StationEvents.Events;
using Content.Shared._Impstation.StrangeMoods;
using Content.Shared.GameTicking.Components;

namespace Content.Server._Impstation.StationEvents.Events;

public sealed class StrangeMoodsUpsetRule : StationEventSystem<StrangeMoodsUpsetRuleComponent>
{
    [Dependency] private readonly StrangeMoodsSystem _moodsSystem = default!;

    protected override void Started(EntityUid uid, StrangeMoodsUpsetRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        // if we want to a new shared mood across thavens, store it so we don't generate unique shared moods
        if (component.NewSharedMoods)
        {
            // for anything with StrangeMoods to get hit with a shared mood rotate.
            var sharedMoods = _moodsSystem.GetSharedMoods().ToList();
            foreach (var mood in sharedMoods)
                _moodsSystem.NewSharedMoods(mood, clearOldMoods: true);
        }

        var query = EntityQueryEnumerator<StrangeMoodsComponent>();
        while (query.MoveNext(out var entityUid, out var comp))
        {
            // refresh the moods of the thavens
            _moodsSystem.RefreshMoods((entityUid, comp));

            // if they have their shared moods updated, no need to renotify them of a mood change
            // as upon shared mood change, it calls NotifyMoodChange already.
            if (!component.NewSharedMoods)
                _moodsSystem.NotifyMoodChange((entityUid, comp));
        }
    }
}

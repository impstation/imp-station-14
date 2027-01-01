using System.Linq;
using Content.Server._Impstation.StationEvents.Components;
using Content.Server._Impstation.StrangeMoods;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;

namespace Content.Server._Impstation.StationEvents.Events;

public sealed class UpsetSharedStrangeMoodsRule : StationEventSystem<UpsetSharedStrangeMoodsRuleComponent>
{
    [Dependency] private readonly StrangeMoodsSystem _moodsSystem = default!;

    protected override void Started(EntityUid uid, UpsetSharedStrangeMoodsRuleComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        var sharedMoods = _moodsSystem.GetSharedMoods().ToList();
        foreach (var mood in sharedMoods)
            _moodsSystem.NewSharedMoods(mood, clearOldMoods: true);
    }
}

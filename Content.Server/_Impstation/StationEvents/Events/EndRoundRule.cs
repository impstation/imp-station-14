using Content.Server._Impstation.StationEvents.Components;
using Content.Server.RoundEnd;
using Content.Server.StationEvents.Events;
using Content.Shared.GameTicking.Components;

namespace Content.Server._Impstation.StationEvents.Events;

/// <summary>
/// Manages <see cref="EndRoundRuleComponent"/>
/// </summary>
public sealed class EndRoundRule : StationEventSystem<EndRoundRuleComponent>
{
    [Dependency] private readonly RoundEndSystem _roundEndSystem = default!;

    protected override void Started(EntityUid uid, EndRoundRuleComponent comp, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, comp, gameRule, args);

        _roundEndSystem.EndRound();
    }
}

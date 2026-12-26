using Content.Server.GameTicking;
using Content.Shared._Impstation.Supermatter.Systems;
using Content.Shared.GameTicking.Components;
using Robust.Shared.Prototypes;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class DestabilizerAffectedSystem : SharedDestabilizerAffectedSystem
{
    [Dependency] private readonly GameTicker _gameTicker = default!;

    protected override void OnDestabilizer(List<EntProtoId<GameRuleComponent>> gameRules)
    {
        foreach (var gameRule in gameRules)
            _gameTicker.StartGameRule(gameRule);
    }
}

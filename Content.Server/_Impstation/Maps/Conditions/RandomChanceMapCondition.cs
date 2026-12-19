using Content.Server.GameTicking;
using Content.Shared.Maps;
using Robust.Shared.Random;

namespace Content.Server._Impstation.Maps.Conditions;

public sealed partial class RandomChanceMapCondition : GameMapCondition
{
    [DataField(required: true)]
    public float Chance;

    protected override bool CheckImplementation(GameMapPrototype map, IEntityManager entMan)
    {
        var gameTicker = entMan.System<GameTicker>();

        // need the seed to be the same for map votes
        var seed = HashCode.Combine(gameTicker.RoundId, map.ID);
        var rand = new Random(seed);

        return rand.Prob(Chance);
    }
}

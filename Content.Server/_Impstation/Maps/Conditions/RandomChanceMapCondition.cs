using Content.Shared.Maps;
using Robust.Shared.Random;

namespace Content.Server._Impstation.Maps.Conditions;

public sealed partial class RandomChanceMapCondition : GameMapCondition
{
    [DataField(required: true)]
    public float Chance;

    public override bool Check(GameMapPrototype map)
    {
        var rand = IoCManager.Resolve<IRobustRandom>();

        return rand.Prob(Chance) ^ Inverted;
    }
}

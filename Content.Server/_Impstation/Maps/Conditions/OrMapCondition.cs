using Content.Shared.Maps;

namespace Content.Server._Impstation.Maps.Conditions;

public sealed partial class OrMapCondition : GameMapCondition
{
    [DataField(required: true)]
    public List<GameMapCondition> Conditions = new();

    public override bool Check(GameMapPrototype map)
    {
        foreach (var condition in Conditions)
            if (condition.Check(map))
                return true ^ Inverted;

        return false ^ Inverted;
    }
}

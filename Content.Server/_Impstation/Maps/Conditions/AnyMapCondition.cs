using Content.Shared.Maps;

namespace Content.Server._Impstation.Maps.Conditions;

public sealed partial class AnyMapCondition : GameMapCondition
{
    [DataField(required: true)]
    public List<GameMapCondition> Conditions = new();

    protected override bool CheckImplementation(GameMapPrototype map, IEntityManager entMan)
    {
        foreach (var condition in Conditions)
            if (condition.Check(map, entMan))
                return true;

        return false;
    }
}

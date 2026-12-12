namespace Content.Shared.Maps;

[ImplicitDataDefinitionForInheritors]
public abstract partial class GameMapCondition
{
    [DataField("inverted")]
    public bool Inverted { get; private set; }
    public bool Check(GameMapPrototype map, IEntityManager entMan) // imp, removed abstract and added IEntityManager entMan
    // imp start
    {
        var res = CheckImplementation(map, entMan);

        // XOR eval to invert the result.
        return res ^ Inverted;
    }

    protected abstract bool CheckImplementation(GameMapPrototype map, IEntityManager entMan);
    // imp end
}

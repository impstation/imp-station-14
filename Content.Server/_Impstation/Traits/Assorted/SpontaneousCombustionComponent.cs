namespace Content.Server.Traits.Assorted;

[RegisterComponent]
public sealed partial class SpontaneousCombustionComponent : Component
{
    [DataField, ViewVariables]
    public float CombustionChance = 0.001f;
}

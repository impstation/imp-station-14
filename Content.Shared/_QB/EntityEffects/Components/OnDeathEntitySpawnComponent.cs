using Robust.Shared.Prototypes;

namespace Content.Shared.QB.EntityEffects.Components;

[RegisterComponent]
public sealed partial class OnDeathEntitySpawnComponent : Component
{
    /// <summary>Entity to spawn around the owner when it dies.</summary>
    [DataField]
    public EntProtoId EntityPrototype = "ShadowKudzu";

    /// <summary>Radius in tiles around the death location to search for spawn positions.</summary>
    [DataField]
    public int Radius = 1;
}

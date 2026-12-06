using Robust.Shared.Prototypes;

namespace Content.Shared.QB.EntityEffects.Components;

[RegisterComponent]
public sealed partial class OnDeathEntitySpawnComponent : Component
{
    [DataField]
    public EntProtoId EntityPrototype = "ShadowKudzu";

    [DataField]
    public int Radius = 1;
}

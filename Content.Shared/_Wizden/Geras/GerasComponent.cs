using Content.Shared.Polymorph;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Wizden.Geras;

/// <summary>
/// This component handles misc. things related to the Geras polymorph.
/// </summary>
[RegisterComponent]
public sealed partial class GerasComponent : Component
{
    [DataField]
    public ProtoId<PolymorphPrototype> GerasPolymorphId = "SlimeMorphGeras";
}

[Serializable, NetSerializable]
public enum GeraColor
{
    Color,
}

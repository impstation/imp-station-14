using Robust.Shared.Serialization;

namespace Content.Shared._Wizden.Geras;

/// <summary>
/// This component handles misc. things related to the Geras polymorph.
/// </summary>
[RegisterComponent]
public abstract partial class GerasComponent : Component
{
}

[Serializable, NetSerializable]
public enum GeraColor
{
    Color,
}

using System;
using Robust.Shared.Prototypes;

namespace Content.Shared.QB.Slasher.Components;

/// <summary>
/// Effigy placement config.
/// </summary>
[RegisterComponent]
public sealed partial class SlasherPlaceEffigyActionComponent : Component
{
    /// <summary>
    /// Effigy prototype spawned on success.
    /// </summary>
    [DataField]
    public EntProtoId EffigyPrototype = "SlasherEffigy";

    /// <summary>
    /// Maximum distance between the user and the chosen placement tile.
    /// </summary>
    [DataField]
    public float PlacementRange = 3f;

    /// <summary>
    /// Channel time before placement.
    /// </summary>
    [DataField]
    public TimeSpan PlacementDoAfterDelay = TimeSpan.FromSeconds(5);
}

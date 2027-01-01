namespace Content.Shared._Impstation.Projectiles;

/// <summary>
///     Raised on an entity when another entity is embedded into it.
/// </summary>
[ByRefEvent]
public readonly record struct EmbeddedEvent(EntityUid? Shooter, EntityUid Embedded)
{
    public readonly EntityUid? Shooter = Shooter;

    /// <summary>
    /// Entity that is embedded into this.
    /// </summary>
    public readonly EntityUid Embedded = Embedded;
}

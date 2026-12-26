namespace Content.Server.QB.Slasher.Components;

/// <summary>
/// Marks the Slasher final boss entity. The paired system gibs humanoid mobs on contact
/// using a sensor fixture, reusing the EventHorizon StartCollideEvent pattern.
/// </summary>
[RegisterComponent]
public sealed partial class SlasherFinalEntityComponent : Component
{
    /// <summary>
    /// Fixture ID that fires the gib event on contact with humanoids.
    /// </summary>
    [DataField]
    public string GibFixtureId = "boss_sensor";

    /// <summary>Lower speed bound passed to the boss's chasing movement.</summary>
    [DataField]
    public float MinSpeed = .5f;

    /// <summary>Upper speed bound passed to the boss's chasing movement.</summary>
    [DataField]
    public float MaxSpeed = .5f;

    /// <summary>Seconds between movement impulses while chasing.</summary>
    [DataField]
    public float ImpulseInterval = 0.25f;

    /// <summary>Maximum distance at which the chasing movement can pursue a target.</summary>
    [DataField]
    public float MaxChaseRadius = 50f;

    /// <summary>Minimum time in seconds between movement direction changes.</summary>
    [DataField]
    public float ChangeVectorMinInterval = 9999f;

    /// <summary>Maximum time in seconds between movement direction changes.</summary>
    [DataField]
    public float ChangeVectorMaxInterval = 9999f;
}

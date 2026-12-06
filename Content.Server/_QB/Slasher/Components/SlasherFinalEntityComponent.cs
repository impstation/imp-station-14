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

    [DataField]
    public float MinSpeed = .5f;

    [DataField]
    public float MaxSpeed = .5f;

    [DataField]
    public float ImpulseInterval = 0.25f;

    [DataField]
    public float MaxChaseRadius = 50f;

    [DataField]
    public float ChangeVectorMinInterval = 9999f;

    [DataField]
    public float ChangeVectorMaxInterval = 9999f;
}

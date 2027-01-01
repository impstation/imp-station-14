using Robust.Shared.Prototypes;

namespace Content.Server.QB.SpawnCrewCorpses;

[RegisterComponent]
public sealed partial class SpawnCrewCorpseComponent : Component
{
    /// <summary>Lower bound of the corpse count before limiting it to the available locations.</summary>
    [DataField]
    public int MinSpawnCount = 1;

    /// <summary>Upper bound of the corpse count. Zero disables spawning.</summary>
    [DataField]
    public int MaxSpawnCount = 1;

    /// <summary>Fallback body to spawn when crew cloning is disabled or unavailable.</summary>
    [DataField]
    public EntProtoId CorpsePrototype = "SalvageHumanCorpse";

    /// <summary>Whether to make dead lookalikes of living crew on the station.</summary>
    [DataField]
    public bool CloneAppearance = true;

    /// <summary>Use each available donor once before repeating a face in the same batch.</summary>
    [DataField]
    public bool DistinctCrewPerBatch = true;

    /// <summary>Display name assigned to each corpse, including crew lookalikes.</summary>
    [DataField]
    public LocId CorpseName = "slasher-vent-corpse-name";
}

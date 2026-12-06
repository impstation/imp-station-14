using Robust.Shared.Prototypes;

namespace Content.Server.QB.SpawnCrewCorpses;

[RegisterComponent]
public sealed partial class SpawnCrewCorpseComponent : Component
{
    [DataField]
    public int MinSpawnCount = 1;

    [DataField]
    public int MaxSpawnCount = 1;

    [DataField]
    public EntProtoId CorpsePrototype = "SalvageHumanCorpse";

    [DataField]
    public bool CloneAppearance = true;

    [DataField]
    public bool DistinctCrewPerBatch = true;

    [DataField]
    public string CorpseName = "unidentified corpse";
}

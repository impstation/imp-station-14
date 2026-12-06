using Robust.Shared.Prototypes;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Configuration for the anomaly burst effigy pulse rule.
/// </summary>
[RegisterComponent, Access(typeof(SlasherGameRuleAnomalyBurstSystem))]
public sealed partial class SlasherGameRuleAnomalyBurstComponent : Component
{
    [DataField]
    public EntProtoId FleshSpawnerPrototype = "SlasherAnomalySpawnerFlesh";

    [DataField]
    public EntProtoId ShadowSpawnerPrototype = "SlasherAnomalySpawnerShadow";

    [DataField]
    public int FleshCount = 2;

    [DataField]
    public int ShadowCount = 1;
}

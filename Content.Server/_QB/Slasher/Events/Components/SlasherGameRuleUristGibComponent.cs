using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server.QB.Slasher.Events;

[RegisterComponent, Access(typeof(SlasherGameRuleUristGibSystem)), AutoGenerateComponentPause]
public sealed partial class SlasherGameRuleUristGibComponent : Component
{
    /// <summary>Body prototypes the pulse can spawn as its decoy.</summary>
    [DataField]
    public List<EntProtoId> UristPrototypes = new()
    {
        "MobHuman",
        "MobMoth",
        "MobReptilian",
        "MobSlimePerson",
        "MobVulpkanin",
        "MobDwarf",
        "MobArachnid",
        "MobGray",
        "MobKodepiia",
    };

    /// <summary>Maximum tile offset from the chosen crew member.</summary>
    [DataField]
    public int SpawnRange = 3;

    /// <summary>Time between the scream and the gib.</summary>
    [DataField]
    public TimeSpan GibDelay = TimeSpan.FromMilliseconds(150);

    /// <summary>Decoy awaiting the gib or cleanup if the rule ends early.</summary>
    [DataField]
    public EntityUid? SpawnedUrist;

    /// <summary>Game time when the decoy should gib.</summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan GibAt;
}

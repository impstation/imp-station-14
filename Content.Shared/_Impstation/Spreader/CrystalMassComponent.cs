using Content.Shared.Maps;
using Content.Shared.Whitelist;
using Robust.Shared.Audio;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.Spreader;

/// <summary>
/// Handles spreading of crystal mass
/// </summary>
[RegisterComponent]
public sealed partial class CrystalMassComponent : Component
{
    /// <summary>
    /// Chance for it to not spread
    /// </summary>
    [DataField]
    public float SpreadChance = 0.5f;

    /// <summary>
    /// Chance for it to play spawning audio.
    /// Used to reduce the concurrent amount of audio playing
    /// </summary>
    [DataField]
    public float SpawningAudioChance = 0.1f;

    /// <summary>
    /// Chance for a secondary entity to spawn instead when spread
    /// </summary>
    [DataField]
    public float SecondaryChance;

    [DataField]
    public EntityWhitelist? DeletionBlacklist;

    [DataField]
    public EntityWhitelist? DeletionSoundWhitelist;

    [DataField]
    public SoundSpecifier DustSound = new SoundPathSpecifier("/Audio/_Impstation/Supermatter/supermatter.ogg")
    {
        Params = AudioParams.Default
            .WithVolume(-5f)
    };

    [DataField]
    public SoundSpecifier SpawningCrystalSound = new SoundPathSpecifier("/Audio/_Impstation/Supermatter/cracking_crystal.ogg")
    {
        Params = AudioParams.Default
            .WithVolume(2f)
            .WithVariation(0.25f)
    };

    [DataField]
    public EntProtoId SecondarySpawnPrototype = "CrystalBulbSpreader";

    [DataField]
    public ProtoId<ContentTileDefinition> MassPlating = "PlatingCrystalMass";
}

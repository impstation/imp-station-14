namespace Content.Server.QB.Slasher.Components;

/// <summary>
/// Configuration for reclaiming and preserving Slasher-owned items across teleports and death.
/// </summary>
[RegisterComponent, Access(typeof(Content.Server.QB.Slasher.SlasherDeathTeleportSystem))]
public sealed partial class SlasherItemRecoveryConfigComponent : Component
{
    /// <summary>
    /// Starter-kit prototype IDs that should bypass cosmetic-slot suppression during reclaim.
    /// </summary>
    [DataField]
    public HashSet<string> CriticalStarterKitPrototypes = ["SlasherPDA"];

    /// <summary>
    /// Maximum radius searched for a nearby valid tile when dropping the nuke disk.
    /// </summary>
    [DataField]
    public int NukeDiskDropSearchRadius = 4;
}

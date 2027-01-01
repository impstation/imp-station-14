using Robust.Shared.Prototypes;

namespace Content.Server.QB.Slasher.Components;

/// <summary>Controls maze generation, spawn validation, and the return portals.</summary>
[RegisterComponent]
public sealed partial class SlasherDeathMazeConfigComponent : Component
{
    /// <summary>Distance in tiles from the maze center to each edge of the canvas.</summary>
    [DataField]
    public int CanvasHalfSize = 160;

    /// <summary>Maximum room width or height in tiles.</summary>
    [DataField]
    public int MaxRoomSize = 5;

    /// <summary>Minimum room width or height in tiles.</summary>
    [DataField]
    public int MinRoomSize = 3;

    /// <summary>Marker placed in rooms that reach the maximum size in both dimensions.</summary>
    [DataField]
    public EntProtoId RoomFillMarkerPrototype = "SlasherDeathMazeRoomFillMarker";

    /// <summary>Parallax displayed on the maze map.</summary>
    [DataField]
    public string Parallax = "SlasherMaze";

    /// <summary>Minimum number of walkable tiles connected to the maze center.</summary>
    [DataField]
    public int DeathMazeMinimumReachableTiles = 50;

    /// <summary>Target spacing in tiles between crew spawn points.</summary>
    [DataField]
    public int DeathMazeSpawnMinSeparation = 4;

    /// <summary>Whether maze validation checks for breathable tiles.</summary>
    [DataField]
    public bool RequireDeathMazeAtmosphere = true;

    /// <summary>Minimum number of reachable tiles with safe atmosphere.</summary>
    [DataField]
    public int DeathMazeMinimumSafeAtmosTiles = 50;

    /// <summary>Whether maze validation checks for powered lights.</summary>
    [DataField]
    public bool RequireDeathMazePower = true;

    /// <summary>Minimum number of powered lights required for validation.</summary>
    [DataField]
    public int DeathMazeMinimumPoweredLights = 1;

    /// <summary>Number of sampling lines used to find fallback hallway spawns.</summary>
    [DataField]
    public int DeathMazeSampleLineCount = 27;

    /// <summary>Maximum length in tiles of each fallback sampling line.</summary>
    [DataField]
    public int DeathMazeSampleLineLength = 99;

    /// <summary>Entity spawned for each exit from the death maze.</summary>
    [DataField]
    public EntProtoId DeathMazePortalPrototype = "MidroundAntagTeleporter";

    /// <summary>Number of return portals to place in addition to the first portal.</summary>
    [DataField]
    public int DeathMazeAdditionalPortalCount = 2;

    /// <summary>Delay before return portals appear after a Slasher enters the maze.</summary>
    [DataField]
    public TimeSpan DeathMazePortalSpawnDelay = TimeSpan.FromSeconds(120);
}

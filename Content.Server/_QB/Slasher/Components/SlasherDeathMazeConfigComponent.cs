using Robust.Shared.Prototypes;

namespace Content.Server.QB.Slasher.Components;

/// <summary>
/// Configuration component for the Slasher death maze.
/// Holds parameters for canvas size, room sizes, and marker prototypes.
/// </summary>
[RegisterComponent]
public sealed partial class SlasherDeathMazeConfigComponent : Component
{
    [DataField]
    public int CanvasHalfSize = 160;

    [DataField]
    public int MaxRoomSize = 5;

    [DataField]
    public int MinRoomSize = 3;

    [DataField]
    public string RoomFillMarkerPrototype = "SlasherDeathMazeRoomFillMarker";

    [DataField]
    public string Parallax = "SlasherMaze";
    
    [DataField]
    public int DeathMazeMinimumReachableTiles = 50;

    [DataField]
    public int DeathMazeSpawnMinSeparation = 4;

    [DataField]
    public bool RequireDeathMazeAtmosphere = true;

    [DataField]
    public int DeathMazeMinimumSafeAtmosTiles = 50;

    [DataField]
    public bool RequireDeathMazePower = true;

    [DataField]
    public int DeathMazeMinimumPoweredLights = 1;

    [DataField]
    public int DeathMazeSampleLineCount = 27;

    [DataField]
    public int DeathMazeSampleLineLength = 99;

    [DataField]
    public EntProtoId DeathMazePortalPrototype = "MidroundAntagTeleporter";

    [DataField]
    public int DeathMazeAdditionalPortalCount = 2;

    [DataField]
    public TimeSpan DeathMazePortalSpawnDelay = TimeSpan.FromSeconds(120);
}

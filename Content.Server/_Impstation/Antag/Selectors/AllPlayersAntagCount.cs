using Robust.Shared.Random;

namespace Content.Server.Antag.Selectors;

/// <summary>
/// Choose everyone to be an antag. Returns 1 less than the player count.
/// </summary>
public sealed partial class AllPlayersAntagCount : AntagCountSelector
{
    public override int GetTargetAntagCount(IRobustRandom random, int playerCount)
    {
        return playerCount - 1;
    }
}

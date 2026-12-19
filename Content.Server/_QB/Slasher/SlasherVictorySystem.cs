using Content.Server.QB.GameTicking.Rules;
using Content.Server.QB.GameTicking.Rules.Components;
using Content.Server.QB.Slasher.Components;
using Content.Server.GameTicking;
using Content.Server.RoundEnd;
using Content.Shared.Flash.Components;
using Content.Shared.QB.Flash.Components;
using Content.Shared.QB.Slasher;
using Content.Shared.QB.Slasher.Components;
using Content.Shared.Audio;
using Content.Shared.GameTicking.Components;
using Content.Shared.Mind;
using Robust.Server.Audio;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Map;
using Robust.Shared.Player;

namespace Content.Server.QB.Slasher;

/// <summary>
/// Handles the full victory sequence once the Slasher effigy is fully fed:
/// stinger, global flash effects, flash weakness application, mass teleport, boss spawn, and round end.
/// </summary>
public sealed class SlasherVictorySystem : EntitySystem
{
    [Dependency] private readonly GameTicker _gameTicker = default!;
    [Dependency] private readonly SharedMindSystem _mind = default!;
    [Dependency] private readonly RoundEndSystem _roundEnd = default!;
    [Dependency] private readonly SlasherDeathTeleportSystem _deathTeleport = default!;
    [Dependency] private readonly SharedTransformSystem _xform = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;

    /// <summary>
    /// Subscribes local events and prepares dependencies for this system.
    /// </summary>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SlasherRuleComponent, SlasherVictoryTimerFiredEvent>(OnVictoryTimerFired);
    }

    /// <summary>
    /// Runs the final slasher victory sequence once the delayed victory timer expires.
    /// </summary>
    /// <param name="rule">Rule entity and component data.</param>
    /// <param name="args">Victory timer event data.</param>
    private void OnVictoryTimerFired(Entity<SlasherRuleComponent> rule, ref SlasherVictoryTimerFiredEvent args)
    {
        if (!TryComp<SlasherVictoryConfigComponent>(rule, out var config))
            throw new InvalidOperationException($"Slasher rule entity {ToPrettyString(rule.Owner)} is missing required {nameof(SlasherVictoryConfigComponent)}.");

        // 1. Global stinger.
        _audio.PlayGlobal(new SoundPathSpecifier("/Audio/Items/Anomaly/shadow_crit.ogg"), Filter.Broadcast(), recordReplay: true, AudioParams.Default.WithVolume(-3f));

        // 2. Global screen-flash via the existing revenant-spook pulse event rule.
        _gameTicker.StartGameRule("SlasherRevenantSpookPulse");

        // 3. Living humanoid players except Slashers gain flash weakness.
        ApplyCrewFlashWeakness();

        // 4. Teleport living humanoid players into valid death-maze tiles.
        TeleportAllPlayersToDeathMaze();

        // 5. Spawn the final entity at death-maze origin.
        SpawnDeathMazeBoss();

        // 6. End the round directly (nuke-style) with a 5-minute restart countdown.
        _roundEnd.EndRound(config.VictoryRoundEndDelay);
    }

    /// <summary>
    /// Applies flash weakness to living humanoid players except Slashers,
    /// making them vulnerable to visual stuns during the victory sequence.
    /// </summary>
    private void ApplyCrewFlashWeakness()
    {
        foreach (var mind in _mind.GetAliveHumans())
        {
            if (mind.Comp.OwnedEntity is not { } uid || HasComp<SlasherRoleComponent>(uid))
                continue;

            EnsureComp<FlashWeaknessComponent>(uid);
        }
    }

    /// <summary>
    /// Teleports living humanoid players, including Slashers, to valid death-maze spawn locations.
    /// Uses separated spawn selection to distribute players throughout the maze.
    /// </summary>
    private void TeleportAllPlayersToDeathMaze()
    {
        var players = new List<EntityUid>();
        foreach (var mind in _mind.GetAliveHumans())
        {
            if (mind.Comp.OwnedEntity is { } uid)
                players.Add(uid);
        }

        var spawns = _deathTeleport.GetSeparatedDeathMazeSpawns(
            players.Count,
            DeathMazeSpawnSelection.Any);

        for (var i = 0; i < players.Count; i++)
        {
            var uid = players[i];
            if (i < spawns.Count)
            {
                if (spawns[i].IsValid(EntityManager))
                    _xform.SetCoordinates(uid, spawns[i]);

                continue;
            }

            if (_deathTeleport.TryGetDeathMazeSpawn(out var fallback, DeathMazeSpawnSelection.Any)
                && fallback.IsValid(EntityManager))
            {
                _xform.SetCoordinates(uid, fallback);
            }
        }
    }

    /// <summary>
    /// Spawns the final Slasher victory entity at the death-maze origin (0,0)
    /// and removes all boss spawner markers from the maze.
    /// </summary>
    private void SpawnDeathMazeBoss()
    {
        if (!_deathTeleport.TryGetDeathMazeOriginCoordinates(out var origin) || !origin.IsValid(EntityManager))
            return;

        Spawn("SlasherFinalEntity", origin);

        var spawnerQuery = EntityQueryEnumerator<SlasherBossSpawnerComponent, TransformComponent>();
        while (spawnerQuery.MoveNext(out var spawner, out _, out var spawnerXform))
        {
            if (spawnerXform.GridUid != _deathTeleport.DeathMazeGrid)
                continue;

            QueueDel(spawner);
        }
    }
}

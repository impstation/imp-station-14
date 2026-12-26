using System.Linq;
using Content.Server.Body.Systems;
using Content.Server.Cloning;
using Content.Server.Station.Systems;
using Content.Shared.Body.Components;
using Content.Shared.Chemistry.Components;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Cloning;
using Content.Shared.Damage;
using Content.Shared.Humanoid;
using Content.Shared.Mind;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Systems;
using Content.Shared.QB.Slasher.Components;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;

namespace Content.Server.QB.SpawnCrewCorpses;

public sealed class SpawnCrewCorpseSystem : EntitySystem
{
    private static readonly ProtoId<CloningSettingsPrototype> CorpseCloneSettings = "SlasherCorpseCloningSettings";

    [Dependency] private readonly BloodstreamSystem _bloodstream = default!;
    [Dependency] private readonly CloningSystem _cloning = default!;
    [Dependency] private readonly SharedMindSystem _mind = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly MetaDataSystem _metaData = default!;
    [Dependency] private readonly SharedAppearanceSystem _appearance = default!;
    [Dependency] private readonly SharedSolutionContainerSystem _solutionContainer = default!;
    [Dependency] private readonly StationSystem _station = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;

    /// <summary>Spawns a batch of crew lookalikes or fallback bodies at distinct candidate locations.</summary>
    public List<EntityUid> SpawnCrewCorpses(IReadOnlyList<EntityCoordinates> candidateCoordinates, SpawnCrewCorpseComponent settings)
    {
        var spawned = new List<EntityUid>();
        if (candidateCoordinates.Count == 0 || settings.MaxSpawnCount <= 0)
            return spawned;

        var coords = candidateCoordinates.ToList();
        _random.Shuffle(coords);

        var count = _random.Next(settings.MinSpawnCount, settings.MaxSpawnCount + 1);
        count = Math.Clamp(count, 1, coords.Count);

        var station = _station.GetOwningStation(coords[0].EntityId);
        var crewSources = settings.CloneAppearance && station is { } stationUid
            ? BuildCrewSourcePool(stationUid)
            : [];
        if (settings.DistinctCrewPerBatch)
            _random.Shuffle(crewSources);

        for (var i = 0; i < count; i++)
        {
            EntityUid? corpse = null;
            if (crewSources.Count > 0)
            {
                var source = settings.DistinctCrewPerBatch
                    ? crewSources[i % crewSources.Count]
                    : _random.Pick(crewSources);

                if (_cloning.TryCloning(source, _transform.ToMapCoordinates(coords[i]), CorpseCloneSettings, out var clone))
                {
                    corpse = clone.Value;
                    CopyBloodReferenceSolution(source, corpse.Value);
                    _mobState.ChangeMobState(corpse.Value, MobState.Dead);
                    _appearance.SetData(corpse.Value, DamageVisualizerKeys.ForceUpdate, true);
                }
            }

            var body = corpse ?? Spawn(settings.CorpsePrototype, coords[i]);
            _metaData.SetEntityName(body, Loc.GetString(settings.CorpseName));
            spawned.Add(body);
        }

        return spawned;
    }

    /// <summary>Finds living non-Slasher crew on the station whose bodies can be cloned.</summary>
    private List<EntityUid> BuildCrewSourcePool(EntityUid station)
    {
        var sources = new List<EntityUid>();
        foreach (var mind in _mind.GetAliveHumans())
        {
            if (mind.Comp.OwnedEntity is not { } crew || TerminatingOrDeleted(crew) ||
                HasComp<SlasherRoleComponent>(crew) || !HasComp<HumanoidAppearanceComponent>(crew) ||
                _station.GetOwningStation(crew) != station)
                continue;

            sources.Add(crew);
        }

        return sources;
    }

    /// <summary>Copies the donor's blood so the lookalike also matches on blood type.</summary>
    private void CopyBloodReferenceSolution(EntityUid source, EntityUid corpse)
    {
        if (!HasComp<BloodstreamComponent>(source) || !HasComp<BloodstreamComponent>(corpse))
            return;

        Entity<SolutionComponent>? sourceBlood = null;
        if (!_solutionContainer.ResolveSolution(source, BloodstreamComponent.DefaultBloodSolutionName, ref sourceBlood, out var sourceBloodSolution))
            return;

        _bloodstream.ChangeBloodReagents(corpse, sourceBloodSolution.Clone());
    }
}

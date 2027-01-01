using System.Diagnostics.CodeAnalysis;
using Content.Shared._Impstation.Nutrition.Events;
using Content.Shared._Impstation.Trackers.Components;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Nutrition;
using Content.Shared.Tag;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.Trackers.Systems;

public sealed partial class TrackFoodsEatenSystem : EntitySystem
{
    [Dependency] private readonly TagSystem _tagSystem = default!;
    [Dependency] private readonly SharedSolutionContainerSystem _solutionContainer = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<TrackFoodsEatenComponent, IngestedSubstanceEvent>(OnFoodEaten);
    }

    private void OnFoodEaten(Entity<TrackFoodsEatenComponent> entity, ref IngestedSubstanceEvent args)
    {
        if (IsInWhitelistList(args.Substance, entity.Comp.WhitelistedTypes) &&
            !IsInBlackList(args.Substance, entity.Comp.BlacklistedTypes) &&
            TryGetProto(args.Substance, out var solidId))
        {
            var id = (EntProtoId)solidId;
            if (!entity.Comp.IngestedEntities.ContainsKey(id))
                entity.Comp.IngestedEntities.Add(id, 1);
            else
                entity.Comp.IngestedEntities[id] += 1;

            /*
            foreach (var reagent in args.Split.Contents)
            {
                if (entity.Comp.IngestedSolutions.TryGetValue(reagent, out var entry))
                    _solutionContainer.try
                else
                    entity.Comp.IngestedSolutions.Add(reagent);
            }*/
        }
    }

    private bool IsInWhitelistList(EntityUid ingested, HashSet<ProtoId<TagPrototype>>? whitelist)
    {
        if (whitelist == null)
            return true;

        foreach (var tag in whitelist)
        {
            if (!_tagSystem.HasTag(ingested, tag))
                return true;
        }

        return false;
    }

    private bool IsInBlackList(EntityUid ingested, HashSet<ProtoId<TagPrototype>>? blacklist)
    {
        if (blacklist == null)
            return false;

        foreach (var tag in blacklist)
        {
            if (!_tagSystem.HasTag(ingested, tag))
                return true;
        }

        return false;
    }

    private bool TryGetProto(EntityUid ingested,
        [NotNullWhen(true)] out EntProtoId? solidId)
    {
        solidId = MetaData(ingested).EntityPrototype?.ID;
        return solidId != null;
    }
}

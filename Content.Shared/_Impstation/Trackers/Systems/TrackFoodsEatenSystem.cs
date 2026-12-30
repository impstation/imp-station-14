using System.Diagnostics.CodeAnalysis;
using Content.Shared._Impstation.Trackers.Components;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Nutrition;
using Content.Shared.Nutrition.Components;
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

        SubscribeLocalEvent<TrackFoodsEatenComponent, IngestedEvent>(OnFoodEaten);
    }

    /// <summary>
    ///     Called whenever an entity ingests something with <see cref="TrackFoodsEatenComponent"/>.<br/>
    ///     This will first check if the component has an ingested tag in the dictionary and then either add it if not, or add to the amount if it does.<br/>
    ///     How much has been eaten is set by how much of the solution <see cref="args"/> passes through.
    /// </summary>
    /// <param name="entity">The Consumer.</param>
    /// <param name="args">The args containing both the food and the solution amount.</param>
    private void OnFoodEaten(Entity<TrackFoodsEatenComponent> entity, ref IngestedEvent args)
    {
        if (!IsInWhitelistList(args.Consumed, entity.Comp.WhitelistedTypes) ||
            IsInBlackList(args.Consumed, entity.Comp.BlacklistedTypes) ||
            !TryComp<TagComponent>(args.Consumed, out var comp) ||
            args.Split.Volume <= 0)
            return;

        foreach (var tag in comp.Tags)
        {
            if (!entity.Comp.IngestedEntities.ContainsKey(tag))
                entity.Comp.IngestedEntities.Add(tag, args.Split.Volume.Float());
            else
                entity.Comp.IngestedEntities[tag] += args.Split.Volume.Float();
        }
    }

    /// <summary>
    ///     Checks if the entity has any of the tags within the whitelist.
    /// </summary>
    /// <param name="ingested">The entity we're checking.</param>
    /// <param name="whitelist">The tag whitelist.</param>
    /// <returns>True if the entity possesses a whitelisted tag.</returns>
    /// <returns>False if the entity does not possess a whitelisted tag.</returns>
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

    /// <summary>
    ///     Checks if the entity has any of the tags within the blacklist.
    /// </summary>
    /// <param name="ingested">The entity we're checking.</param>
    /// <param name="blacklist">The tag blacklist.</param>
    /// <returns>True if the entity possesses a blacklisted tag.</returns>
    /// <returns>False if the entity does not possess a blacklisted tag.</returns>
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
}

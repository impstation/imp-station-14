using Content.Shared._Impstation.Trackers.Components;
using Content.Shared.EntityTable;
using Content.Shared.EntityTable.Conditions;
using Content.Shared.EntityTable.EntitySelectors;
using Content.Shared.Tag;
using Robust.Shared.Prototypes;
using YamlDotNet.Core.Tokens;

namespace Content.Shared._Impstation.EntityTable.Conditions;

/// <summary>
///     Used for checking if an entity has ingested substances containing particular tags. <br/>
///     Entities are required to have <see cref="TrackFoodsEatenComponent"/> for this check to work.
/// </summary>
public sealed partial class RequireIngestedCondition : EntityTableCondition
{
    public const string SelfContextKey = "Self";

    /// <summary>
    ///     A dictionary listing any of the foods the entity needs to have consumed and how much they need to have consumed. <br/>
    ///     If the amount set is 0, then amount check is ignored.
    /// </summary>
    [DataField]
    public Dictionary<ProtoId<TagPrototype>, float> RequiredFoods = new Dictionary<ProtoId<TagPrototype>, float>();

    /// <summary>
    ///     If all of the tags in the dictionary are required to have been consumed.
    /// </summary>
    [DataField]
    public bool RequireAll = false;

    /// <summary>
    ///     If true, then when a check succeeds, the storage will reduce by the required amount.
    /// </summary>
    [DataField]
    public bool ReduceOnTrue = false;

    /// <summary>
    ///     Goes through the inputted entity tags to check if any match Any/All tags in <see cref="RequiredFoods"/>. <br/>
    ///     If <see cref="ReduceOnTrue"/> is true then the amounts within the storage will be reduced by the quantities set in <see cref="RequiredFoods"/> but only if the overall checks succeed.
    /// </summary>
    /// <param name="root">The root selector, unused.</param>
    /// <param name="entMan">The Entity Manager.</param>
    /// <param name="proto">The Prototype Manager, unused.</param>
    /// <param name="ctx">The inputted Context containing the Entity.</param>
    /// <returns>True if the entity has eaten the required tags and their amounts.<br/></returns>
    /// <returns>False if the entity cannot be retrieved, lacks <see cref="TrackFoodsEatenComponent"/> or does not meet the required consumption.</returns>
    protected override bool EvaluateImplementation(EntityTableSelector root,
        IEntityManager entMan,
        IPrototypeManager proto,
        EntityTableContext ctx)
    {
        if (!ctx.TryGetData<EntityUid>(SelfContextKey, out var self))
            return false;

        if (!entMan.TryGetComponent<TrackFoodsEatenComponent>(self, out var tracker))
            return false;

        var tagFound = false;

        var amountsToReduce = new Dictionary<ProtoId<TagPrototype>, float>();

        foreach (var entry in RequiredFoods)
        {
            if (!HasRequired(entry, tracker) && RequireAll)
            {
                tagFound = false;
                break;
            }

            if (HasRequired(entry, tracker) && RequireAll)
            {
                amountsToReduce.Add(entry.Key, entry.Value);
                continue;
            }

            if (HasRequired(entry, tracker))
            {
                tracker.IngestedEntities[entry.Key] -= entry.Value;
                tagFound = true;
                break;
            }
        }

        // Go through and reduce the tracker amounts if desired.
        // If any become empty, remove them.
        if (tagFound && ReduceOnTrue)
        {
            foreach (var entry in amountsToReduce)
            {
                tracker.IngestedEntities[entry.Key] -= entry.Value;

                if (tracker.IngestedEntities[entry.Key] <= 0)
                    tracker.IngestedEntities.Remove(entry.Key);
            }
        }

        return tagFound;
    }

    /// <summary>
    ///     Checks the given tag & amount in the dictionary.
    /// </summary>
    /// <param name="checking">The entry we're checking for.</param>
    /// <param name="tracker">The storage we're looking in.</param>
    /// <returns>True if the tag is found & amount matches.<br/></returns>
    /// <returns>False if the tag is not found or amount does not match.</returns>
    private bool HasRequired(KeyValuePair<ProtoId<TagPrototype>, float> checking, TrackFoodsEatenComponent? tracker)
    {
        if (tracker == null)
            return false;

        return (tracker.IngestedEntities.ContainsKey(checking.Key) &&
                checking.Value <= 0 ||
                tracker.IngestedEntities[checking.Key] >= checking.Value);
    }
}

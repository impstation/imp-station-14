using Content.Shared._Impstation.Trackers.Components;
using Content.Shared.EntityTable;
using Content.Shared.EntityTable.Conditions;
using Content.Shared.EntityTable.EntitySelectors;
using Content.Shared.Tag;
using Robust.Shared.Prototypes;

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
    [DataField("requiredFoods")]
    public Dictionary<ProtoId<TagPrototype>, float> RequiredFoods = new Dictionary<ProtoId<TagPrototype>, float>();

    /// <summary>
    ///     If all of the tags in the dictionary are required to have been consumed.
    /// </summary>
    [DataField("requireAll")]
    public bool RequireAll = false;

    /// <summary>
    ///     Goes through the inputted entity tags to check if any match Any/All tags in <see cref="RequiredFoods"/>. <br/>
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

        foreach (var entProtoId in RequiredFoods)
        {
            if (tracker.IngestedEntities.ContainsKey(entProtoId.Key) &&
                entProtoId.Value <= 0 ||
                tracker.IngestedEntities[entProtoId.Key] >= entProtoId.Value)
                return true;
        }

        return false;
    }
}

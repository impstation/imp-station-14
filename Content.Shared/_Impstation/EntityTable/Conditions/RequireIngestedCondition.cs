using Content.Shared._Impstation.Trackers.Components;
using Content.Shared.EntityTable;
using Content.Shared.EntityTable.Conditions;
using Content.Shared.EntityTable.EntitySelectors;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.EntityTable.Conditions;

public sealed partial class RequireIngestedCondition : EntityTableCondition
{
    public const string SelfContextKey = "Self";

    [DataField("requiredFoods")]
    public HashSet<EntProtoId> RequiredFoods = new HashSet<EntProtoId>();

    [DataField("requireAll")]
    public bool RequireAll = false;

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
            if (tracker.IngestedEntities.ContainsKey(entProtoId))
                return true;
        }

        return false;
    }
}

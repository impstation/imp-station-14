using Content.Shared.Chemistry.Reagent;
using Content.Shared.Tag;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.Trackers.Components;

[RegisterComponent]
public sealed partial class TrackFoodsEatenComponent : Component
{
    /// <summary>
    /// Only substances with these tags will be tracked
    /// If this is left empty, then all substances will be tracked
    /// </summary>
    [DataField("whitelist")]
    public HashSet<ProtoId<TagPrototype>>? WhitelistedTypes = default!;

    /// <summary>
    /// Only substances without these tags will be tracked
    /// </summary>
    [DataField("blacklist")]
    public HashSet<ProtoId<TagPrototype>>? BlacklistedTypes = default!;

    /// <summary>
    /// The entities that the entity has ingested and how many times
    /// </summary>
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<EntProtoId, int> IngestedEntities = new();

    /// <summary>
    /// The solutions that the entity has ingested
    /// </summary>
    [ViewVariables(VVAccess.ReadOnly)]
    public HashSet<ReagentQuantity> IngestedSolutions = default!;
}

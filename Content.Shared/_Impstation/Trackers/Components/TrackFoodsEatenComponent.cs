using Content.Shared.Chemistry.Reagent;
using Content.Shared.Tag;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.Trackers.Components;

[RegisterComponent]
public sealed partial class TrackFoodsEatenComponent : Component
{
    /// <summary>
    ///     Only entities with these tags will be tracked
    ///     If this is left empty, then all substances will be tracked
    /// </summary>
    [DataField("whitelist")]
    public HashSet<ProtoId<TagPrototype>>? WhitelistedTypes = default!;

    /// <summary>
    ///     Only entities without these tags will be tracked
    /// </summary>
    [DataField("blacklist")]
    public HashSet<ProtoId<TagPrototype>>? BlacklistedTypes = default!;

    /// <summary>
    ///     Stores each tag from the foods and entity consumes as well as the solution quantity eaten.
    /// </summary>
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<ProtoId<TagPrototype>, float> IngestedEntities = new();

    /// <summary>
    ///     If this isn't empty then only tags that start with the inputted string will be tracked.
    /// </summary>
    /// <remarks>If you wanted to ONLY tag food tags, you would tag foods "FoodThing" and then make this "Food"</remarks>
    [DataField]
    public string TrackTagsStarting = "";
}

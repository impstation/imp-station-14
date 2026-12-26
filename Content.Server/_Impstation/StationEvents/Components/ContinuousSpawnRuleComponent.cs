using Content.Server._Impstation.StationEvents.Events;
using Content.Shared.Destructible.Thresholds;
using Content.Shared.EntityTable.EntitySelectors;
using Robust.Shared.Map;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server._Impstation.StationEvents.Components;

[RegisterComponent, AutoGenerateComponentPause, Access(typeof(ContinuousSpawnRule))]
public sealed partial class ContinuousSpawnRuleComponent : Component
{
    [DataField(required: true)]
    public EntityTableSelector Table = default!;

    [DataField]
    public MinMax Amount = new(1, 1);

    [DataField, ViewVariables]
    public MinMax? Radius;

    [DataField, ViewVariables]
    public LocId? NearestNavBeaconAnnouncement;

    [DataField]
    public MinMax TimeBetweenSpawn = new(1, 1);

    [DataField, ViewVariables]
    public LocId? NearestNavBeaconEndAnnouncement;

    [ViewVariables]
    public string? NearestNavBeacon;

    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan TimeUntilNextSpawn;

    [ViewVariables]
    public List<TileRef> AvailableTiles = new();
}

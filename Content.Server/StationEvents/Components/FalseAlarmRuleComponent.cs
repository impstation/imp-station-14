using Content.Server.StationEvents.Events;
using Robust.Shared.Prototypes;

namespace Content.Server.StationEvents.Components;

[RegisterComponent, Access(typeof(FalseAlarmRule))]
public sealed partial class FalseAlarmRuleComponent : Component
{
    /// <summary>The event whose warning to play, or null to pick a random event.</summary>
    [DataField]
    public EntProtoId? AnnouncementRule;
}

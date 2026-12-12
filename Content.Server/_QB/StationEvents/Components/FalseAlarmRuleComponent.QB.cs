using Robust.Shared.Prototypes;

namespace Content.Server.StationEvents.Components;

public sealed partial class FalseAlarmRuleComponent
{
    /// <summary>The event whose warning to play, or null to pick a random event.</summary>
    [DataField]
    public EntProtoId? AnnouncementRule;
}

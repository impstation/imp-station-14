using Content.Server._Impstation.StationEvents.Events;

namespace Content.Server._Impstation.StationEvents.Components;

[RegisterComponent, Access(typeof(DisruptEvacuationRule))]
public sealed partial class DisruptEvacuationRuleComponent : Component
{
    [DataField(required: true)]
    public LocId EvacRecallAnnouncement;

    [DataField(required: true)]
    public LocId EvacRecallAnnouncementSender;

    [DataField]
    public Color EvacRecallAnnouncementColor = Color.Yellow;

    [DataField(required: true)]
    public LocId ConsoleCancelMessage;
}

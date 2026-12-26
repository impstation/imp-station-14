using Content.Server._Impstation.StationEvents.Events;

namespace Content.Server._Impstation.StationEvents.Components;

[RegisterComponent, Access(typeof(DisruptEvacuationRule))]
public sealed partial class DisruptEvacuationRuleComponent : Component
{
    [DataField(required: true)]
    public LocId RecallMessage;

    [DataField(required: true)]
    public LocId RecallSender;

    [DataField]
    public Color RecallColor = Color.Yellow;

    [DataField(required: true)]
    public LocId ConsoleCancelMessage;
}

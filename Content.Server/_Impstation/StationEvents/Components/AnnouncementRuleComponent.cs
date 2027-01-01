namespace Content.Server._Impstation.StationEvents.Components;

/// <summary>
/// Used for easily sending custom delayed announcements
/// </summary>
/// <remarks>
/// StationEventComponent start/end announcement should suffice for most cases
/// </remarks>
[RegisterComponent]
public sealed partial class AnnouncementRuleComponent : Component
{
    [DataField(required: true)]
    public string Id;

    [DataField(required: true)]
    public LocId Message;

    [DataField(required: true)]
    public LocId Sender;

    [DataField]
    public Color Color = Color.Yellow;
}

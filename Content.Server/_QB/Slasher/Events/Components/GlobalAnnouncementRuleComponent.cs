using Robust.Shared.Audio;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Configuration for a global randomized announcement rule.
/// </summary>
[RegisterComponent, Access(typeof(GlobalAnnouncementRule))]
public sealed partial class GlobalAnnouncementRuleComponent : Component
{
    /// <summary>Locale keys for the pool of corrupted announcement messages. One is picked at random.</summary>
    [DataField]
    public List<LocId> AnnouncementLocaleKeys = new()
    {
        "slasher-pulse-announcement-1",
        "slasher-pulse-announcement-2",
        "slasher-pulse-announcement-3",
    };

    /// <summary>Localized name shown as the sender of the announcement.</summary>
    [DataField]
    public LocId SenderLocaleKey = "slasher-pulse-announcement-sender";

    /// <summary>Whether the announcement should play a sound.</summary>
    [DataField]
    public bool PlaySound = true;

    /// <summary>Sounds to choose from when the announcement plays.</summary>
    [DataField]
    public List<SoundSpecifier> AnnouncementSounds = new()
    {
        new SoundPathSpecifier("/Audio/Misc/redalert.ogg"),
        new SoundPathSpecifier("/Audio/Misc/bluealert.ogg"),
        new SoundPathSpecifier("/Audio/Misc/notice2.ogg"),
    };

    /// <summary>Color of the announcement text.</summary>
    [DataField]
    public Color Color = Color.Red;
}

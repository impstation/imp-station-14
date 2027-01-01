using Robust.Shared.Prototypes;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Configuration for a randomized fax send rule.
/// </summary>
[RegisterComponent, Access(typeof(FaxSendRule))]
public sealed partial class FaxSendRuleComponent : Component
{
    /// <summary>Minimum number of random non-captain faxes to target.</summary>
    [DataField]
    public int MinRandomFaxes = 2;

    /// <summary>Maximum number of random non-captain faxes to target.</summary>
    [DataField]
    public int MaxRandomFaxes = 4;

    /// <summary>Paper title used for spooky faxes.</summary>
    [DataField]
    public string PrintoutTitle = "priority transmission";

    /// <summary>Locale keys for fax body messages. One key is chosen per pulse and reused for every selected fax.</summary>
    [DataField]
    public List<string> MessageLocaleKeys = new()
    {
        "slasher-pulse-fax-message-1",
        "slasher-pulse-fax-message-2",
        "slasher-pulse-fax-message-3",
    };
}

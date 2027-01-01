using Content.Shared.Destructible.Thresholds;
using Robust.Shared.Maths;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Controls how many station lights are selected and what color their bulbs become.
/// </summary>
[RegisterComponent, Access(typeof(LightBulbColorRule))]
public sealed partial class LightBulbColorRuleComponent : Component
{
    /// <summary>How many fixtures to sample before skipping ones without a bulb.</summary>
    [DataField]
    public MinMax Lights = new(15, 30);

    /// <summary>Color applied to the bulbs in the selected fixtures.</summary>
    [DataField]
    public Color BulbColor = Color.Red;
}

using Content.Server._Impstation.StationEvents.Events;
using Content.Shared.Destructible.Thresholds;

namespace Content.Server._Impstation.StationEvents.Components;


/// <summary>
///     Gamerule that starts & ends the resonance cascade event
/// </summary>
[RegisterComponent, Access(typeof(CascadeRule))]
public sealed partial class CascadeRuleComponent : Component
{
    /// <summary>
    /// Amount of singularities to spawn once the round ends
    /// </summary>
    [DataField]
    public MinMax MinMaxSingularity = new(2, 4);

    /// <summary>
    /// Amount of crystal mass to spawn throughout the station
    /// </summary>
    [DataField]
    public MinMax MinMaxCrystalMassSpawn = new(3, 4);

    [DataField]
    public bool MidRuleAnnouncementCompleted;
}

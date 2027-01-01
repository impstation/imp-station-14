using Content.Server._Impstation.StationEvents.Events;
using Content.Shared.Destructible.Thresholds;

namespace Content.Server._Impstation.StationEvents.Components;

/// <summary>
/// Gamerule that creates the crystal mass for cascade delamination
/// </summary>
[RegisterComponent, Access(typeof(CascadeRule))]
public sealed partial class CascadeRuleComponent : Component
{
    /// <summary>
    /// Amount of crystal mass to spawn throughout the station
    /// </summary>
    [DataField]
    public MinMax MinMaxCrystalMassSpawn = new(3, 4);
}

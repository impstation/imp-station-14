using Content.Shared.Chemistry.Reagent;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._AS.Traits;

/// <summary>
/// Component for swapping blood reagents. Used with <see cref="BloodSwapSystem"/>.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(raiseAfterAutoHandleState: true), Access(typeof(BloodSwapSystem))]
public sealed partial class BloodSwapComponent : Component
{
    /// <summary>
    /// What reagent you're trying to swap the bloodstream to.
    /// </summary>
    [DataField(required: true), AutoNetworkedField, ViewVariables(VVAccess.ReadOnly)]
    public ProtoId<ReagentPrototype>? BloodReagent; // Imp - string? -> ProtoId<ReagentPrototype>?
}

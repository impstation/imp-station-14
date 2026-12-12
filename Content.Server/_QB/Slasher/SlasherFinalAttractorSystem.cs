using Content.Server.QB.Slasher.Components;
using Content.Shared.QB.Slasher.Components;
using Robust.Shared.Timing;

namespace Content.Server.QB.Slasher;

/// <summary>
/// Initializes bookkeeping for Slasher final chase-target state.
/// Target selection is handled by ChasingWalk's default behavior.
/// </summary>
public sealed class SlasherFinalChaseTargetSystem : EntitySystem
{
    [Dependency] private readonly IGameTiming _timing = default!;

    /// <summary>
    /// Subscribes local events and prepares dependencies for this system.
    /// </summary>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SlasherFinalChaseTargetComponent, MapInitEvent>(OnMapInit);
    }

    /// <summary>
    /// Seeds the pulse timer when the attractor entity initializes on a map.
    /// </summary>
    /// <param name="ent">Entity and attractor component data.</param>
    /// <param name="args">Map initialization event data.</param>
    private void OnMapInit(Entity<SlasherFinalChaseTargetComponent> ent, ref MapInitEvent args)
    {
        ent.Comp.LastPulseTime = _timing.CurTime;
    }
}

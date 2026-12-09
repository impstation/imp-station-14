using Content.Server.QB.Slasher.Components;
using Content.Server.Physics.Components;
using Content.Shared.Gibbing;
using Content.Shared.QB.Slasher.Components;
using Content.Shared.Humanoid;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs;
using Robust.Shared.Physics.Events;

namespace Content.Server.QB.Slasher;

/// <summary>
/// Gibs humanoid mobs that contact the Slasher final boss.
/// Uses a sensor fixture so the boss phases through walls while still triggering on mob collision.
/// Pattern mirrors EventHorizonSystem.OnStartCollide.
/// </summary>
public sealed class SlasherFinalEntitySystem : EntitySystem
{
    [Dependency] private readonly GibbingSystem _gibbing = default!;

    /// <summary>
    /// Subscribes local events and prepares dependencies for this system.
    /// </summary>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SlasherFinalEntityComponent, MapInitEvent>(OnMapInit);
        SubscribeLocalEvent<SlasherFinalEntityComponent, StartCollideEvent>(OnStartCollide);
    }

    /// <summary>Applies the boss's movement settings when it enters the map.</summary>
    private void OnMapInit(Entity<SlasherFinalEntityComponent> ent, ref MapInitEvent args)
    {
        var targeter = EnsureComp<SlasherFinalChaseTargetComponent>(ent);
        targeter.LastPulseTime = default;
    }

    /// <summary>
    /// Gibs valid living humanoid collision targets that touch the boss sensor fixture.
    /// </summary>
    /// <param name="ent">Entity and final-boss component data.</param>
    /// <param name="args">Collision start event data.</param>
    private void OnStartCollide(Entity<SlasherFinalEntityComponent> ent, ref StartCollideEvent args)
    {
        // Only trigger on the designated sensor fixture.
        if (args.OurFixtureId != ent.Comp.GibFixtureId)
            return;

        var other = args.OtherEntity;

        // Only gib humanoids — skips objects, projectiles, etc.
        if (!HasComp<HumanoidAppearanceComponent>(other))
            return;

        // Slashers are immune; don't gib each other or themselves.
        if (HasComp<SlasherRoleComponent>(other))
            return;

        // Don't gib corpses.
        if (TryComp<MobStateComponent>(other, out var mobState)
            && mobState.CurrentState == MobState.Dead)
            return;

        _gibbing.Gib(other);
    }
}

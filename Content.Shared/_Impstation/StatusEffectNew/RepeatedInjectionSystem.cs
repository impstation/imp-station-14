using Content.Shared._Impstation.StatusEffectNew.Components;
using Content.Shared.StatusEffectNew;
using Content.Shared.StatusEffectNew.Components;
using Robust.Shared.Timing;
using Content.Shared.Chemistry.Reagent;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Chemistry.Components;
using Content.Shared.Body.Components;
using Content.Shared.Mobs.Systems;

namespace Content.Shared._Impstation.StatusEffectNew;

// <summary>
// Repeatedly injects entities with a certain reagent after set amount of time
// </summary>
public sealed class RepeatedInjectionSystem : EntitySystem
{
    [Dependency] private readonly IGameTiming _timing = default!; // for the timing in between injections
    [Dependency] private readonly SharedSolutionContainerSystem _solutionContainer = default!; // for the bloodstream solution container of the entity

    [Dependency] private readonly MobStateSystem _mobState = default!; // for if the entity in crit or dead

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RepeatedInjectionStatusEffectComponent, StatusEffectAppliedEvent>(OnStatusEffectApplied);
    }

    private void OnStatusEffectApplied(Entity<RepeatedInjectionStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {
        ent.Comp.NextInjectionTime = _timing.CurTime + ent.Comp.TimeBetweenInjections; // set the timing for the first injection when the status effect is applied
        Dirty(ent); // send the client the updated field
    } // god I don't know what I'm doing lmao

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<RepeatedInjectionStatusEffectComponent, StatusEffectComponent>(); // grab all entities with the component
        while (query.MoveNext(out var statusEnt, out var repeatedInject, out var statusComp)) // iterate over each entity
        {
            if (repeatedInject.NextInjectionTime > _timing.CurTime) // if the current time has not met the timer:
            {
                continue; // skip this entity
            }

            if (statusComp.AppliedTo == null) // if the status effect isn't applied to anything:
            {
                repeatedInject.NextInjectionTime = _timing.CurTime + repeatedInject.TimeBetweenInjections; // update the timer with the new time
                Dirty(statusEnt, repeatedInject); // send the client the updated field
                continue; // skip this entity
            }

            if (!TryComp<BloodstreamComponent>(statusComp.AppliedTo, out var bloodstreamComp)) // grab the target entity's bloodstream comp, if it doesn't have it:
            {
                repeatedInject.NextInjectionTime = _timing.CurTime + repeatedInject.TimeBetweenInjections; // update the timer with the new time
                Dirty(statusEnt, repeatedInject); // send the client the updated field
                continue; // skip this entity
            }

            if (!_solutionContainer.TryGetInjectableSolution(statusComp.AppliedTo.Value, out var injectableSolutionComp, out var injectSolution)) // get the target entity's solution to be injected into, if it doesn't have one:
            {
                repeatedInject.NextInjectionTime = _timing.CurTime + repeatedInject.TimeBetweenInjections; // update the timer with the new time
                Dirty(statusEnt, repeatedInject); // send the client the updated field
                continue; // skip this entity. this should never trigger if the entity has a bloodstream I think
            }

            if (_mobState.IsDead(statusComp.AppliedTo.Value) && !repeatedInject.WorksWhileDead) // if the target is dead and WorksWhileDead is set to False
            {
                repeatedInject.NextInjectionTime = _timing.CurTime + repeatedInject.TimeBetweenInjections; // update the timer with the new time
                Dirty(statusEnt, repeatedInject); // send the client the updated field
                continue; // skip this entity
            }

            if (_mobState.IsCritical(statusComp.AppliedTo.Value) && !repeatedInject.WorksWhileCrit) // if the target is crit and WorksWhileCrit is set to False
            {
                repeatedInject.NextInjectionTime = _timing.CurTime + repeatedInject.TimeBetweenInjections; // update the timer with the new time
                Dirty(statusEnt, repeatedInject); // send the client the updated field
                continue; // skip this entity
            }

            Solution inject = new([new(repeatedInject.ReagentId, repeatedInject.Amount)]); // make a new solution to be injected

            _solutionContainer.Inject(statusComp.AppliedTo.Value, injectableSolutionComp.Value, inject); // inject the target entity with the solution that was just made

            repeatedInject.NextInjectionTime = _timing.CurTime + repeatedInject.TimeBetweenInjections; // update the timer with the new time
            Dirty(statusEnt, repeatedInject); // send the client the updated field
        }
    }
}

using Content.Server._Impstation.Heretic.EntitySystems;
using Content.Server._Impstation.Heretic.Ritual;
using Content.Server.Popups;
using Content.Shared._Impstation.Heretic;
using Content.Shared._Impstation.Heretic.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.Heretic.Prototypes;
using Content.Shared.Humanoid;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Components;
using Content.Shared.Popups;
using Content.Shared.Speech.Muting;

namespace Content.Server.Heretic.Ritual;

/// <summary>
/// Behavior for creating mute ghouls. Inherits from <see cref="SacrificeBehaviorSystem"/>
/// </summary>
public sealed partial class MuteGhoulifyBehaviorSystem : SacrificeBehaviorSystem
{
    [Dependency] private readonly MinionSystem _minion = default!;
    [Dependency] private readonly PopupSystem _popup = default!;
    [Dependency] private readonly IComponentFactory _factory = default!;
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly DamageableSystem _dmg = default!;

    public override void Initialize()
    {
        base.Initialize();
    }

    public override bool DoRitual(EntityUid performer, EntityUid platform, HereticRitualPrototype ritual)
    {
        if (!ritual.Components.TryGetComponent<MuteGhoulifyBehaviorComponent>(_factory, out var comp))
            return false;

        // Check if there's even anything on the circle, if there is, add it to a list.
        var lookup = _lookup.GetEntitiesInRange(platform, .75f);

        // If there's Nothing, tell the performer.
        if (lookup.Count == 0)
        {
            Popup.PopupEntity(Loc.GetString("heretic-ritual-fail-sacrifice"), platform, performer);
            return false;
        }

        foreach (var look in lookup)
        {
            if (!TryComp<MobStateComponent>(look, out var mobstate) // only mobs
            || !HasComp<HumanoidAppearanceComponent>(look) // player races only
            || HasComp<NoSacrificeComponent>(look) // no reusing corpses
            || HasComp<GhoulComponent>(look)) // shouldn't happen because they gib on death but. sanity check
                continue;

            if (mobstate.CurrentState != MobState.Alive)
                Uids.Add(look);

            if (mobstate.CurrentState == MobState.Critical) // if still alive, do enough damage to kill
            {
                _dmg.TryChangeDamage(look, comp.SacDamage, true, origin: performer);
            }
        }

        // If we have less corpses than what is required by the ritual, tell the performer.
        if (Uids.Count < comp.Min)
        {
            Popup.PopupEntity(Loc.GetString("heretic-ritual-fail-sacrifice-ineligible"), platform, performer);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Turns the entity being sacrificed into a mute ghoul.
    /// </summary>
    /// <param name="performer">Entity performing the ritual.</param>
    public void DoMuteGhoulifyRitualEffect(EntityUid performer)
    {
        // Make ghoul.
        foreach (var uid in Uids)
        {
            var ghoul = new GhoulComponent()
            {
                // 125 health, for mobs with 200 health baseline.
                HealthDivisor = 1.60
            };
            AddComp(uid, ghoul, overwrite: true);
            EnsureComp<MutedComponent>(uid);

            // Convert the entity into a ghoul.
            var minion = EnsureComp<MinionComponent>(uid);
            minion.BoundOwner = performer;
            _minion.ConvertEntityToMinion((uid, minion), true);

            // Show a big popup to everyone in the vicinity.
            _popup.PopupEntity(Loc.GetString("heretic-flesh-revive-finish"), uid, PopupType.LargeCaution);
        }

        // Reset the list of UIDs.
        Uids = [];
    }
}

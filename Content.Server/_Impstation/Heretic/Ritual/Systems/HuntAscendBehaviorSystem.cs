using Content.Server._Impstation.Heretic.Ritual;
using Content.Shared.Cuffs.Components;
using Content.Shared.Heretic.Prototypes;
using Content.Shared._Impstation.Heretic;
using Content.Shared._Impstation.Heretic.Components;
using Content.Shared.Humanoid;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Components;
using Content.Shared.Damage.Systems;

namespace Content.Server.Heretic.Ritual;

/// <summary>
/// Behavior for hunt path ascensions. Inherits from <see cref="SacrificeBehaviorSystem"/>
/// </summary>
public sealed partial class HuntAscendBehaviorSystem : SacrificeBehaviorSystem
{
    [Dependency] private readonly IComponentFactory _factory = default!;
    [Dependency] private readonly EntityLookupSystem _lookup = default!;
    [Dependency] private readonly DamageableSystem _dmg = default!;

    /// <summary>
    /// List of entities that meet the conditions for the hunt ascension.
    /// </summary>
    private List<EntityUid> _usableUids = new();

    public override void Initialize()
    {
        base.Initialize();
    }

    public override bool DoRitual(EntityUid performer, EntityUid platform, HereticRitualPrototype ritual)
    {
        if (!ritual.Components.TryGetComponent<AshAscendBehaviorComponent>(_factory, out var comp))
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
    /// Conditions check for the hunt ascension.
    /// </summary>
    /// <param name="performer">Entity performing the ritual.</param>
    /// <param name="platform">The transmutation rune.</param>
    /// <returns>If the conditions succeed or not.</returns>
    public bool DoHuntAscendRitual(EntityUid performer, EntityUid platform, HereticRitualPrototype ritual)
    {
        if (!ritual.Components.TryGetComponent<HuntAscendBehaviorComponent>(_factory, out var comp))
            return false;

        // This is effectively just the ash ascencion but with cuffed corpses.
        // Check for cuffed corpses.
        for (int i = 0; i < comp.Max; i++)
        {
            if (EntityManager.TryGetComponent<CuffableComponent>(Uids[i], out var cuff))
                if (!cuff.CanStillInteract)
                    _usableUids.Add(Uids[i]);
        }

        // If the amount of cuffed corpses is less than the minimum required to execute the ritual, tell the performer.
        if (_usableUids.Count < comp.Min)
        {
            Popup.PopupEntity(Loc.GetString("heretic-ritual-fail-sacrifice-hunt"), platform, performer);
            return false;
        }

        // Reset _usableUids.
        _usableUids = [];
        return true;
    }
}

using Content.Shared.Atmos.Rotting;
using Content.Shared.Chat;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Systems;
using Content.Shared.DoAfter;
using Content.Shared.Electrocution;
using Content.Shared.Interaction;
using Content.Shared.Item.ItemToggle;
using Content.Shared.Mind;
using Content.Shared.Mobs;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Popups;
using Content.Shared.PowerCell;
using Content.Shared.Timing;
using Content.Shared.Traits.Assorted;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Player;
using Content.Shared._Impstation.Traits; // imp rdnr
using Content.Shared.Whitelist; // Imp RDNR
using Content.Shared.Random.Helpers; // Imp RDNR
using Robust.Shared.Random; // imp rdnr
using Robust.Shared.Timing; // imp multitool defib

namespace Content.Shared.Medical;

/// <summary>
/// This handles interactions and logic relating to <see cref="DefibrillatorComponent"/>
/// </summary>
public abstract class SharedDefibrillatorSystem : EntitySystem
{
    [Dependency] private readonly SharedChatSystem _chat = default!;
    [Dependency] private readonly DamageableSystem _damageable = default!;
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly SharedElectrocutionSystem _electrocution = default!;
    [Dependency] private readonly ISharedPlayerManager _player = default!;
    [Dependency] private readonly ItemToggleSystem _toggle = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly MobThresholdSystem _mobThreshold = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly PowerCellSystem _powerCell = default!;
    [Dependency] private readonly SharedRottingSystem _rotting = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedMindSystem _mind = default!;
    [Dependency] private readonly UseDelaySystem _useDelay = default!;
    [Dependency] private readonly SharedInteractionSystem _interactionSystem = default!;
    [Dependency] private readonly IGameTiming _timing = default!; // Imp, RDNR
    [Dependency] private readonly EntityWhitelistSystem _whitelist = default!; // imp multitool defib

    private readonly HashSet<EntityUid> _interacters = new();

    public override void Initialize()
    {
        SubscribeLocalEvent<DefibrillatorComponent, AfterInteractEvent>(OnAfterInteract);
        SubscribeLocalEvent<DefibrillatorComponent, DefibrillatorZapDoAfterEvent>(OnDoAfter);
    }

    private void OnAfterInteract(Entity<DefibrillatorComponent> ent, ref AfterInteractEvent args)
    {
        if (args.Handled || args.Target is not { } target)
            return;

        args.Handled = TryStartZap(ent.AsNullable(), target, args.User);
    }

    private void OnDoAfter(Entity<DefibrillatorComponent> ent, ref DefibrillatorZapDoAfterEvent args)
    {
        if (args.Handled || args.Cancelled)
            return;

        if (args.Target is not { } target)
            return;

        if (!CanZap(ent.AsNullable(), target, args.User))
            return;

        args.Handled = true;
        Zap(ent.AsNullable(), target, args.User);
    }

    /// <summary>
    /// Checks if you can actually defib a target.
    /// </summary>
    /// <param name="ent">The defbrillator being used.</param>
    /// <param name="target">Uid of the target getting defibbed.</param>
    /// <param name="user">Uid of the entity using the defibrillator.</param>
    /// <param name="targetCanBeAlive">
    /// If true, the target can be alive. If false, the function will check if the target is alive and will return false if they are.
    /// </param>
    /// <returns>
    /// Returns true if the target is valid to be defibed, false otherwise.
    /// </returns>
    public bool CanZap(Entity<DefibrillatorComponent?> ent, EntityUid target, EntityUid? user = null, bool targetCanBeAlive = false)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        if (!_toggle.IsActivated(ent.Owner) && !ent.Comp.IgnoreToggle) // imp ignoretoggle
        {
            _popup.PopupClient(Loc.GetString("defibrillator-not-on"), ent.Owner, user);
            return false;
        }

        if (!TryComp<UseDelayComponent>(ent, out var useDelay) || _useDelay.IsDelayed((ent.Owner, useDelay), ent.Comp.DelayId))
            return false;

        if (!TryComp<MobStateComponent>(target, out var mobState))
            return false;

        if (!_powerCell.HasActivatableCharge(ent.Owner, user: user, predicted: true) && !ent.Comp.IgnorePowerCell) // imp ignorepowercell
            return false;

        if (!targetCanBeAlive && _mobState.IsAlive(target, mobState))
            return false;

        if (!targetCanBeAlive && !ent.Comp.CanDefibCrit && _mobState.IsCritical(target, mobState))
            return false;

        // imp
        return _whitelist.IsWhitelistPassOrNull(ent.Comp.Whitelist, target);
    }

    /// <summary>
    /// Tries to start defibrillating the target. If the target is valid, will start the defib do-after.
    /// </summary>
    /// <param name="ent">The defbrillator being used.</param>
    /// <param name="target">Uid of the target getting defibbed.</param>
    /// <param name="user">Uid of the entity using the defibrillator.</param>
    /// <returns>
    /// Returns true if the defibrillation do-after started, otherwise false.
    /// </returns>
    public bool TryStartZap(Entity<DefibrillatorComponent?> ent, EntityUid target, EntityUid user)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        if (!CanZap(ent, target, user))
            return false;


        if (ent.Comp.SkipDoAfter) // imp add, multitool defib
        {
            Zap(ent, target, user);
            return false;
        }

        _audio.PlayPredicted(ent.Comp.ChargeSound, ent.Owner, user);
        return _doAfter.TryStartDoAfter(
            new DoAfterArgs(EntityManager, user, TimeSpan.FromSeconds(ent.Comp.DoAfterDuration), new DefibrillatorZapDoAfterEvent(),
            ent.Owner, target, ent.Owner) // imp doafter -> fromseconds
            {
                NeedHand = true,
                BreakOnMove = !ent.Comp.AllowDoAfterMovement
            });
    }

    /// <summary>
    /// Tries to defibrillate the target with the given defibrillator.
    /// </summary>
    /// <param name="ent">The defbrillator being used.</param>
    /// <param name="target">Uid of the target getting defibbed.</param>
    /// <param name="user">Uid of the entity using the defibrillator.</param>
    public void Zap(Entity<DefibrillatorComponent?> ent, EntityUid target, EntityUid user)
    {
        if (!Resolve(ent, ref ent.Comp))
            return;

        if (!_powerCell.TryUseActivatableCharge(ent.Owner, user: user) && !ent.Comp.IgnorePowerCell) //imp, check IgnorePowerCell
            return;

        var selfEvent = new SelfBeforeDefibrillatorZapsEvent(user, ent.Owner, target);
        RaiseLocalEvent(user, selfEvent);

        target = selfEvent.DefibTarget;

        // Ensure thet new target is still valid.
        if (selfEvent.Cancelled || !CanZap(ent, target, user, true))
            return;

        var targetEvent = new TargetBeforeDefibrillatorZapsEvent(user, ent.Owner, target);
        RaiseLocalEvent(target, targetEvent);

        target = targetEvent.DefibTarget;

        if (targetEvent.Cancelled || !CanZap(ent, target, user, true))
            return;

        if (!TryComp<MobStateComponent>(target, out var targetMobState))
            return;

        _audio.PlayPredicted(ent.Comp.ZapSound, ent.Owner, user);
        _electrocution.TryDoElectrocution(target, ent.Owner, ent.Comp.ZapDamage, TimeSpan.FromSeconds(ent.Comp.WritheDuration), true, ignoreInsulation: true); // imp timespan

        _interactionSystem.GetEntitiesInteractingWithTarget(target, _interacters);
        foreach (var other in _interacters)
        {
            if (other == user)
                continue;

            // Anyone else still operating on the target gets zapped too
            _electrocution.TryDoElectrocution(other, null, ent.Comp.ZapDamage, TimeSpan.FromSeconds(ent.Comp.WritheDuration), true); // imp timespan
        }

        if (TryComp<UseDelayComponent>(ent, out var useDelay))
        {
            _useDelay.SetLength((ent.Owner, useDelay), ent.Comp.ZapDelay, id: ent.Comp.DelayId);
            _useDelay.TryResetDelay((ent.Owner, useDelay), id: ent.Comp.DelayId);
        }

        var failedRevive = true;
        if (_rotting.IsRotten(target))
        {
            if (ent.Comp.ShowMessages) //imp add if
                _chat.TrySendInGameICMessage(ent.Owner, Loc.GetString("defibrillator-rotten"),
                    InGameICChatType.Speak, true);
        }
        else if (TryComp<UnrevivableComponent>(target, out var unrevivable))
        {
            if (ent.Comp.ShowMessages) //imp add if
                _chat.TrySendInGameICMessage(ent.Owner, Loc.GetString(unrevivable.ReasonMessage),
                    InGameICChatType.Speak, true);
        }
        else if (_mobState.IsDead(target, targetMobState)) // imp, added to the entire else
        {
            /* imp, made the aphyx heal always apply since dead check is done for the entire else
            if (_mobState.IsDead(target, targetMobState))
            */
            _damageable.TryChangeDamage(target, ent.Comp.ZapHeal, true, origin: user);

            // Imp A successful defib requires post-zap damage to be below the target's dead threshold.
            // This preserves species-specific revive limits (e.g. human/ungu use different crit thresholds).
            if (TryComp<MobThresholdsComponent>(target, out var targetThresholds) &&
                TryComp<DamageableComponent>(target, out var targetDamageable) &&
                _mobThreshold.TryGetThresholdForState(target, MobState.Dead, out var deadThreshold, targetThresholds) &&
                targetDamageable.TotalDamage < deadThreshold)
            {
                // imp edit start, rdnr
                if (TryComp<RandomUnrevivableComponent>(target, out var rdnr))
                {
                    // TODO: Replace with RandomPredicted once the engine PR is merged
                    var seed = SharedRandomExtensions.HashCodeCombine((int)_timing.CurTick.Value, GetNetEntity(ent).Id);
                    var rand = new System.Random(seed);

                    if (rand.Prob(rdnr.Chance))
                    {
                        if (ent.Comp.ShowMessages)
                            _chat.TrySendInGameICMessage(ent.Owner, Loc.GetString("defibrillator-unrevivable"), InGameICChatType.Speak, true);
                        var addDnr = EnsureComp<UnrevivableComponent>(target);
                        addDnr.Cloneable = true;
                        RemComp<RandomUnrevivableComponent>(target);
                    }
                    else
                    {
                        failedRevive = false;
                        rdnr.Chance += 0.1f;
                        Dirty(target, rdnr);
                    }
                }
                else
                // imp edit end, rdnr
                {
                    /* Imp, move mobstate logic to be handled elsewhere
                    _mobState.ChangeMobState(target, MobState.Critical, targetMobState, user);
                    */
                    failedRevive = false;
                }

                if (!failedRevive) // imp edit, move handling of after revival logic into a if statement, as RDNR could roll
                {
                    // imp allowskipcrit start - skip critical if damage is defibrillator can skip the 'crit' state (and damage is less than crit state)
                    if ((ent.Comp.AllowSkipCrit &&
                        _mobThreshold.TryGetThresholdForState(target, MobState.Critical, out var critThreshold, targetThresholds) &&
                        targetDamageable.TotalDamage < critThreshold)
                        || !_mobThreshold.TryGetThresholdForState(target, MobState.Critical, out var _, targetThresholds)) // always skip crit if no 'crit' state
                        _mobState.ChangeMobState(target, MobState.Alive, targetMobState, user);
                    else
                        _mobState.ChangeMobState(target, MobState.Critical, targetMobState, user);
                    // imp end

                    if (_mind.TryGetMind(target, out var mindUid, out var mindComp) &&
                        _player.TryGetSessionById(mindComp.UserId, out var playerSession))
                    {
                        // notify them they're being revived.
                        if (mindComp.CurrentEntity != target)
                            OpenReturnToBodyEui((mindUid, mindComp), playerSession);
                    }
                    else
                    {
                        if (ent.Comp.ShowMessages) //imp add if
                            _chat.TrySendInGameICMessage(ent.Owner, Loc.GetString("defibrillator-no-mind"),
                                InGameICChatType.Speak, true);
                    }
                }
            }
        }

        var sound = failedRevive
            ? ent.Comp.FailureSound
            : ent.Comp.SuccessSound;
        _audio.PlayPredicted(sound, ent.Owner, user);

        // if we don't have enough power left for another shot, turn it off
        if (!_powerCell.HasActivatableCharge(ent.Owner))
            _toggle.TryDeactivate(ent.Owner);

        var ev = new TargetDefibrillatedEvent(user, (ent.Owner, ent.Comp));
        RaiseLocalEvent(target, ref ev);
    }

    // TODO: SharedEuiManager so that we can just directly open the eui from shared.
    protected virtual void OpenReturnToBodyEui(Entity<MindComponent> mind, ICommonSession session) { }
}

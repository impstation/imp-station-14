using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.DoAfter;
using Content.Shared.GameTicking.Components;
using Content.Shared.Interaction;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.Supermatter.Systems;

public abstract partial class SharedSupermatterSystem
{
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;

    private void InitializeDestabilizer()
    {
        SubscribeLocalEvent<SupermatterDestabilizerComponent, AfterInteractEvent>(OnDestabilizerAfterInteract);
        SubscribeLocalEvent<SupermatterComponent, SupermatterDestabilizerDoAfterEvent>(OnSupermatterDestabilizerDoAfter);
    }

    private void OnDestabilizerAfterInteract(Entity<SupermatterDestabilizerComponent> ent, ref AfterInteractEvent args)
    {
        if (args.Handled || !args.CanReach || args.Target is not { } target)
            return;

        if (!TryComp<SupermatterComponent>(target, out var supermatter)
            || supermatter.ForcedDelamination != null
            || !supermatter.Destabilizable)
            return;

        if (StagedThreshold.GetHighestThresholdRatio(target, SupermatterConstants.DamageKey) >= ent.Comp.MaxDamageRatio)
        {
            _popup.PopupClient(Loc.GetString("supermatter-destabilize-integrity-low"), target, args.User);
            args.Handled = true;
            return;
        }

        _popup.PopupClient(Loc.GetString("supermatter-destabilize-start"), target, args.User);

        args.Handled = _doAfter.TryStartDoAfter(new DoAfterArgs(EntityManager, args.User, ent.Comp.Delay, new SupermatterDestabilizerDoAfterEvent(), target, target, args.Used)
        {
            BreakOnDamage = true,
            BreakOnMove = true,
            NeedHand = true,
        });
    }

    private void OnSupermatterDestabilizerDoAfter(Entity<SupermatterComponent> ent, ref SupermatterDestabilizerDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled)
            return;

        if (ent.Comp.ForcedDelamination != null)
            return;

        if (!TryComp<SupermatterDestabilizerComponent>(args.Used, out var destabilizer))
            return;

        OnSupermatterDestabilizerDoAfter(destabilizer.GameRules);
        ent.Comp.ForcedDelamination = destabilizer.Delamination;
        Dirty(ent);

        _popup.PopupClient(Loc.GetString("supermatter-destabilize-end"), ent, args.User);
        PredictedQueueDel(args.Used);

        args.Handled = true;
    }

    // TODO: have this all in shared once adding gamerules is in shared
    protected virtual void OnSupermatterDestabilizerDoAfter(List<EntProtoId<GameRuleComponent>> gameRules) { }
}

[Serializable, NetSerializable]
public sealed partial class SupermatterDestabilizerDoAfterEvent : SimpleDoAfterEvent;

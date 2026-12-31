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
        SubscribeLocalEvent<SupermatterComponent, DestabilizerDoAfterEvent>(OnDestabilizerDoAfter);
    }

    private void OnDestabilizerAfterInteract(Entity<SupermatterDestabilizerComponent> ent, ref AfterInteractEvent args)
    {
        if (args.Handled || !args.CanReach || args.Target is not { } target)
            return;

        if (!TryComp<SupermatterComponent>(target, out var supermatter)
            || !supermatter.DestabilizerAffected)
            return;

        if (StagedThreshold.GetHighestThresholdRatio(target, SupermatterConstants.DamageKey) >= ent.Comp.MaxPercentDamage)
        {
            _popup.PopupClient(Loc.GetString("destabilize-integrity-low"), target, args.User);
            args.Handled = true;
            return;
        }

        _popup.PopupClient(Loc.GetString("destabilize-start"), target, args.User);

        args.Handled = _doAfter.TryStartDoAfter(new DoAfterArgs(EntityManager, args.User, ent.Comp.RequiredTime, new DestabilizerDoAfterEvent(), target, target, args.Used)
        {
            BreakOnDamage = true,
            BreakOnMove = true,
            NeedHand = true,
        });
    }

    private void OnDestabilizerDoAfter(Entity<SupermatterComponent> ent, ref DestabilizerDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled)
            return;

        if (!TryComp<SupermatterDestabilizerComponent>(args.Used, out var destabilizer))
            return;

        OnDestabilizerDoAfter(destabilizer.AddedGameRules);
        ent.Comp.ForcedDelamination = destabilizer.Delamination;

        _popup.PopupClient(Loc.GetString("destabilize-end"), ent, args.User);
        PredictedQueueDel(args.Used);

        args.Handled = true;
    }

    // TODO: have this all in shared once adding gamerules is in shared
    protected virtual void OnDestabilizerDoAfter(List<EntProtoId<GameRuleComponent>> gameRules) { }
}

[Serializable, NetSerializable]
public sealed partial class DestabilizerDoAfterEvent : SimpleDoAfterEvent;

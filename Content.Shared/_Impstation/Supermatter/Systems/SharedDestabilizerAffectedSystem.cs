using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.DoAfter;
using Content.Shared.GameTicking.Components;
using Content.Shared.Interaction;
using Content.Shared.Popups;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.Supermatter.Systems;

public abstract partial class SharedDestabilizerAffectedSystem : EntitySystem
{
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly StagedThresholdSystem _stagedThreshold = default!;
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<DestabilizerAffectedComponent, InteractUsingEvent>(OnItemInteract);
        SubscribeLocalEvent<SupermatterComponent, DestabilizerDoAfterEvent>(OnDestabilizerDoAfter);
    }

    private void OnItemInteract(Entity<DestabilizerAffectedComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled)
            return;

        if (!TryComp<SupermatterDestabilizerComponent>(args.Used, out var destabilizer))
            return;

        if (!TryComp<SupermatterComponent>(ent, out var supermatter))
            return;

        if (supermatter.ForcedDelamination != null)
            return;

        if (_stagedThreshold.GetHighestThresholdPercentage(ent.Owner, SupermatterConstants.DamageKey) >= destabilizer.MaxPercentDamage)
        {
            _popup.PopupClient(Loc.GetString("destabilize-integrity-low"), ent, args.User);
            return;
        }

        _popup.PopupClient(Loc.GetString("destabilize-start"), ent, args.User);

        args.Handled = _doAfter.TryStartDoAfter(new DoAfterArgs(EntityManager, args.User, destabilizer.RequiredTime, new DestabilizerDoAfterEvent(), ent, ent, args.Used)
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

        OnDestabilizer(destabilizer.AddedGameRules);

        ent.Comp.ForcedDelamination = destabilizer.Delamination;
        Dirty(ent);

        _popup.PopupClient(Loc.GetString("destabilize-end"), ent, args.User);
        PredictedQueueDel(args.Used);

        args.Handled = true;
    }

    // TODO: have this all in shared once adding gamerules is in shared
    protected virtual void OnDestabilizer(List<EntProtoId<GameRuleComponent>> gameRules) { }
}

[Serializable, NetSerializable]
public sealed partial class DestabilizerDoAfterEvent : SimpleDoAfterEvent;

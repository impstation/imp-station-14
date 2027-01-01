using Content.Shared._Impstation.AnimalHusbandry.Components;
using Content.Shared._Impstation.AnimalHusbandry.Events.AnimalAnalyzer;
using Content.Shared._Impstation.AnimalHusbandry.UI;
using Content.Shared.Disposal;
using Content.Shared.DoAfter;
using Content.Shared.Interaction;
using Content.Shared.Interaction.Events;
using Content.Shared.Item.ItemToggle;
using Content.Shared.Item.ItemToggle.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.AnimalHusbandry.EntitySystems;

public sealed partial class AnimalAnalyzerSystem : EntitySystem
{
    [Dependency] private readonly SharedDoAfterSystem _doAfter = default!;
    [Dependency] private readonly SharedUserInterfaceSystem _interface = default!;
    [Dependency] private readonly ItemToggleSystem _toggle = default!;
    [Dependency] private readonly SharedInteractionSystem _interaction = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<AnimalAnalyzerComponent, AfterInteractEvent>(OnAfterInteract);
        SubscribeLocalEvent<AnimalAnalyzerComponent, AnimalAnalyzerDoafterEvent>(OnDoAfter);

        SubscribeLocalEvent<AnimalAnalyzerComponent, BoundUserInterfaceCheckRangeEvent>(OnUiRangeCheck);
        SubscribeLocalEvent<AnimalAnalyzerComponent, BoundUIClosedEvent>(OnUiClosed);
        SubscribeLocalEvent<AnimalAnalyzerComponent, ItemToggledEvent>(OnToggled);
        SubscribeLocalEvent<AnimalAnalyzerComponent, DroppedEvent>(OnDropped);
        SubscribeLocalEvent<AnimalAnalyzerComponent, EntGotInsertedIntoContainerMessage>(OnInserted);
    }

    private void OnAfterInteract(Entity<AnimalAnalyzerComponent> entity, ref AfterInteractEvent args)
    {
        if (args.Handled || args.Target is not { } target || !args.CanReach)
            return;

        if (!TryAnalyze(ref target, args.User, out var attempt))
            return;

        args.Handled = _doAfter.TryStartDoAfter(new DoAfterArgs(
            EntityManager,
            args.User,
            entity.Comp.ScanDelay,
            new AnimalAnalyzerDoafterEvent(),
            entity,
            target: target,
            used: entity
        )
        {
            BreakOnMove = true,
            NeedHand = true,
        });
    }

    private void OnDoAfter(Entity<AnimalAnalyzerComponent> entity, ref AnimalAnalyzerDoafterEvent args)
    {
        if (args.Handled || args.Cancelled || args.Target is not { } target)
            return;

        if (!TryAnalyze(ref target, args.User, out var attempt))
            return;

        entity.Comp.Scanned = target;
        entity.Comp.ScannedProto = attempt.TargetProto;
        entity.Comp.User = args.User;
        Dirty(entity);

        _audio.PlayPredicted(entity.Comp.ScanningEndSound, entity.Owner, args.Args.User);

        _toggle.TryActivate(entity.Owner);
        _interface.OpenUi(entity.Owner, AnimalAnalyzerUiKey.Key, args.Args.User);
        UpdateAnalyzerUi(entity);

        args.Handled = true;
    }

    private bool TryAnalyze(ref EntityUid target, EntityUid analyzer, out AnimalAnalyzerAttemptEvent attempt)
    {
        attempt = new AnimalAnalyzerAttemptEvent(analyzer);

        RaiseLocalEvent(target, ref attempt);
        if (!attempt.Handled)
            return false;

        target = attempt.Target ?? target;
        return true;
    }

    private void UpdateAnalyzerUi(Entity<AnimalAnalyzerComponent> entity)
    {
        if (entity.Comp.Scanned is not { } target || !_interface.IsUiOpen(entity.Owner, AnimalAnalyzerUiKey.Key))
            return;

        _interface.SetUiState(entity.Owner, AnimalAnalyzerUiKey.Key, BuildAnalyzerUiState(target, entity.Comp.ScannedProto));
    }

    private AnimalAnalyzerState BuildAnalyzerUiState(EntityUid target, EntProtoId? targetProto)
    {
        return new AnimalAnalyzerState
        {
            Target = GetNetEntity(target),
            TargetProto = targetProto
        };
    }

    private void StopAnalyzer(Entity<AnimalAnalyzerComponent> entity)
    {
        if (entity.Comp.Scanned == null)
            return;

        entity.Comp.Scanned = null;
        entity.Comp.ScannedProto = null;
        entity.Comp.User = null;
        Dirty(entity);

        _toggle.TryDeactivate(entity.Owner);
        _interface.CloseUi(entity.Owner, AnimalAnalyzerUiKey.Key);
    }

    #region UIChanges

    private void OnUiRangeCheck(Entity<AnimalAnalyzerComponent> ent, ref BoundUserInterfaceCheckRangeEvent args)
    {
        if (args.Result == BoundUserInterfaceRangeResult.Fail || !args.UiKey.Equals(AnimalAnalyzerUiKey.Key))
            return;

        if (ent.Comp.User is not { } user || args.Actor.Owner != user || ent.Comp.Scanned is not { } target
            || Deleted(target) || !_interaction.InRangeUnobstructed(user, target))
        {
            args.Result = BoundUserInterfaceRangeResult.Fail;
        }
    }

    private void OnUiClosed(Entity<AnimalAnalyzerComponent> ent, ref BoundUIClosedEvent args)
    {
        if (!args.UiKey.Equals(AnimalAnalyzerUiKey.Key) || args.Actor != ent.Comp.User)
            return;

        StopAnalyzer(ent);
    }

    private void OnToggled(Entity<AnimalAnalyzerComponent> ent, ref ItemToggledEvent args)
    {
        if (!args.Activated)
            StopAnalyzer(ent);
    }

    private void OnDropped(Entity<AnimalAnalyzerComponent> ent, ref DroppedEvent args)
    {
        StopAnalyzer(ent);
    }

    private void OnInserted(Entity<AnimalAnalyzerComponent> ent, ref EntGotInsertedIntoContainerMessage args)
    {
        StopAnalyzer(ent);
    }

    #endregion
}

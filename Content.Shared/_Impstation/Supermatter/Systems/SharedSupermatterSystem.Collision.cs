using Content.Shared._Impstation.Projectiles;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.Database;
using Content.Shared.Interaction;
using Content.Shared.Interaction.Components;
using Content.Shared.Mobs.Components;
using Content.Shared.Popups;
using Content.Shared.Projectiles;
using Content.Shared.Whitelist;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Events;

namespace Content.Shared._Impstation.Supermatter.Systems;

public abstract partial class SharedSupermatterSystem
{
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly EntityWhitelistSystem _whitelist = default!;
    private EntityQuery<UnremoveableComponent> _unremoveableQuery;
    private EntityQuery<ProjectileComponent> _projectileQuery;
    private EntityQuery<MobStateComponent> _mobStateQuery;
    private EntityQuery<PhysicsComponent> _physicsQuery;

    private void InitializeCollision()
    {
        _unremoveableQuery = GetEntityQuery<UnremoveableComponent>();
        _projectileQuery = GetEntityQuery<ProjectileComponent>();
        _mobStateQuery = GetEntityQuery<MobStateComponent>();
        _physicsQuery = GetEntityQuery<PhysicsComponent>();

        SubscribeLocalEvent<SupermatterComponent, InteractUsingEvent>(OnItemInteract);
        SubscribeLocalEvent<SupermatterComponent, InteractHandEvent>(OnHandInteract);
        SubscribeLocalEvent<SupermatterComponent, StartCollideEvent>(OnCollideEvent);
        SubscribeLocalEvent<SupermatterComponent, EmbeddedEvent>(OnEmbedded);
    }

    private void OnItemInteract(Entity<SupermatterComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled || EntityManager.IsQueuedForDeletion(args.Used))
            return;

        if (_whitelist.IsWhitelistPass(ent.Comp.CollisionBlacklist, args.Used))
            return;

        if (_unremoveableQuery.HasComp(args.Used))
        {
            if (EntityManager.IsQueuedForDeletion(args.User))
                return;

            if (_whitelist.IsWhitelistPass(ent.Comp.CollisionBlacklist, args.User))
                return;

            _popup.PopupPredicted(Loc.GetString("supermatter-collide-insert-unremoveable-user", ("sm", ent), ("item", args.Used)),
                                Loc.GetString("supermatter-collide-insert-unremoveable", ("target", args.User), ("sm", ent), ("item", args.Used)),
                                ent, args.User, PopupType.LargeCaution);
            AdminLogger.Add(LogType.EntityDelete, LogImpact.High, $"{ToPrettyString(args.User):target} touched {ToPrettyString(ent):uid} with {ToPrettyString(args.Used):item} and both were destroyed at {Transform(ent).Coordinates:coordinates}");

            AbsorbPower(ent, args.User, true);
            PredictedSpawnAtPosition(ent.Comp.CollisionResultPrototype, Transform(args.User).Coordinates);
            PredictedQueueDel(args.User);
        }
        else
        {
            _popup.PopupPredicted(Loc.GetString("supermatter-collide-insert-user", ("sm", ent), ("item", args.Used)),
                                Loc.GetString("supermatter-collide-insert", ("target", args.User), ("sm", ent), ("item", args.Used)),
                                ent, args.User, PopupType.LargeCaution);
            AdminLogger.Add(LogType.EntityDelete, LogImpact.High, $"{ToPrettyString(args.User):target} touched {ToPrettyString(ent):uid} with {ToPrettyString(args.Used):item} and destroyed it at {Transform(ent).Coordinates:coordinates}");
        }

        AbsorbPower(ent, args.Used, true);
        Audio.PlayPredicted(ent.Comp.DustSound, ent, args.User);
        PredictedQueueDel(args.Used);

        args.Handled = true;
    }

    private void OnHandInteract(Entity<SupermatterComponent> ent, ref InteractHandEvent args)
    {
        if (args.Handled)
            return;

        args.Handled = TryCollision(ent, args.User);
    }

    private void OnCollideEvent(Entity<SupermatterComponent> ent, ref StartCollideEvent args)
    {
        if (args.OtherBody.BodyType == BodyType.Static)
            return;

        TryCollision(ent, args.OtherEntity);
    }

    private void OnEmbedded(Entity<SupermatterComponent> ent, ref EmbeddedEvent args)
    {
        TryCollision(ent, args.Embedded);
    }

    private bool TryCollision(Entity<SupermatterComponent> ent, EntityUid target)
    {
        if (EntityManager.IsQueuedForDeletion(target))
            return false;

        if (_whitelist.IsWhitelistPass(ent.Comp.CollisionBlacklist, target))
            return false;

        if (!_projectileQuery.HasComp(target))
        {
            var popup = "supermatter-collide";

            if (_mobStateQuery.HasComp(target))
            {
                popup = "supermatter-collide-mob";
                PredictedSpawnAtPosition(ent.Comp.CollisionResultPrototype, Transform(target).Coordinates);
            }

            var targetProto = Prototype(target);
            if (targetProto != null && targetProto.ID != ent.Comp.CollisionResultPrototype)
            {
                _popup.PopupPredicted(Loc.GetString(popup, ("sm", ent.Owner), ("target", target)),
                                        ent, target, PopupType.LargeCaution);
                Audio.PlayPredicted(ent.Comp.DustSound, ent, target);
            }

            AdminLogger.Add(LogType.EntityDelete, LogImpact.High, $"{ToPrettyString(target):target} collided with {ToPrettyString(ent):uid} at {Transform(ent).Coordinates:coordinates}");

            AbsorbPower(ent, target, true);
        }
        else
            AbsorbPower(ent, target);

        PredictedQueueDel(target);
        return true;
    }

    private void AbsorbPower(Entity<SupermatterComponent> ent, EntityUid target, bool matterPower = false)
    {
        var power = 0f;
        if (!ent.Comp.HasBeenPowered)
            LogFirstPower(ent, target);

        if (_mobStateQuery.HasComp(target))
            power += SupermatterConstants.BaseMobMatterPower;

        // TODO: predict SingularityFood giving matter power
        if (_projectileQuery.TryComp(target, out var projectile))
            power += (float)projectile.Damage.GetTotal();
        else if (_physicsQuery.TryComp(target, out var physics))
            power += physics.Mass;

        if (matterPower)
            ent.Comp.MatterPower += power;
        else
            ent.Comp.Power += power;
    }
}

using Content.Shared.Climbing.Events;
using Content.Shared.Gravity;
using Content.Shared.Item;
using Content.Shared.Movement.Pulling.Systems;
using Content.Shared.Throwing;
using Content.Shared.Whitelist;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Events;

namespace Content.Shared._Impstation.Ledges;

/// <summary>
/// this is kind of just turnstile system with all the access reading stuff trimmed out
/// it now also throws you in the direction you are moving if you approach the correct side of the fixture
/// </summary>
public abstract partial class SharedLedgeSystem : EntitySystem
{
    [Dependency] private readonly EntityWhitelistSystem _entityWhitelist = default!;
    [Dependency] private readonly PullingSystem _pulling = default!;
    [Dependency] private readonly SharedGravitySystem _gravity = default!;
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly ThrowingSystem _throwing = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<LedgeComponent, PreventCollideEvent>(OnPreventCollide);
        SubscribeLocalEvent<LedgeComponent, EndCollideEvent>(OnEndCollide);
        SubscribeLocalEvent<LedgeComponent, ClimbedOnEvent>(OnClimb);
    }
    /// <summary>
    /// lets stuff through if it's currently going through or isn't whitelisted to interact and lets stuff through if its not traveling in the block direction
    /// </summary>
    private void OnPreventCollide(Entity<LedgeComponent> ent, ref PreventCollideEvent args)
    {
        if (args.Cancelled || !args.OurFixture.Hard || !args.OtherFixture.Hard)
            return;

        if (!TryComp<PhysicsComponent>(args.OtherEntity, out var physComp) || HasComp<ItemComponent>(args.OtherEntity))
            return;

        var isAirborne = physComp.BodyStatus == BodyStatus.InAir || _gravity.IsWeightless(args.OtherEntity);

        if (ent.Comp.CollideExceptions.Contains(args.OtherEntity)
            || _entityWhitelist.IsWhitelistFail(ent.Comp.InteractWhitelist, args.OtherEntity)
            || isAirborne)
        {
            args.Cancelled = true;
            return;
        }

        if (_pulling.GetPuller(args.OtherEntity) is { } puller && ent.Comp.CollideExceptions.Contains(puller))
        {
            ent.Comp.CollideExceptions.Add(args.OtherEntity);
            Dirty(ent);
            args.Cancelled = true;
            return;
        }

        if (BlockDirection(ent, args.OtherEntity))
        {
            ent.Comp.CollideExceptions.Add(args.OtherEntity);

            var xform = Transform(args.OtherEntity);
            var throwing = xform.LocalRotation.ToWorldVec() * ent.Comp.JumpDistance;
            var direction = xform.Coordinates.Offset(throwing);

            _throwing.TryThrow(args.OtherEntity, direction, ent.Comp.JumpThrowSpeed, pushbackRatio: 8, friction: 1f, recoil: false);

            args.Cancelled = true;
            Dirty(ent);
        }
        else
            Dirty(ent);
    }

    private void OnEndCollide(Entity<LedgeComponent> ent, ref EndCollideEvent args)
    {
        if (!args.OurFixture.Hard)
        {
            ent.Comp.CollideExceptions.Remove(args.OtherEntity);
            Dirty(ent);
        }
    }

    /// <summary>
    /// lets you climb up the ledge passing the blocker
    /// </summary>
    private void OnClimb(Entity<LedgeComponent> ent, ref ClimbedOnEvent args)
    {
        ent.Comp.CollideExceptions.Add(args.Climber);
        Dirty(ent);
    }

    /// <summary>
    /// Uses the approach and rotate angles to decide where to block
    /// </summary>
    protected bool BlockDirection(Entity<LedgeComponent> ent, EntityUid other)
    {
        var xform = Transform(ent);
        var otherXform = Transform(other);

        var (pos, rot) = _transform.GetWorldPositionRotation(xform);
        var otherPos = _transform.GetWorldPosition(otherXform);

        var approachAngle = (pos - otherPos).ToAngle();
        var rotateAngle = rot.ToWorldVec().ToAngle();

        var diff = Math.Abs(approachAngle - rotateAngle);
        diff %= MathHelper.TwoPi;
        if (diff > Math.PI)
            diff = MathHelper.TwoPi - diff;

        return diff > 3 * Math.PI / 4;
    }

}

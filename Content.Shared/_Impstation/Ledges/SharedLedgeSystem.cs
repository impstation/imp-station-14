using System.Reflection.Metadata;
using Robust.Shared.Physics.Events;
using Content.Shared.Whitelist;
using Content.Shared.Climbing.Events;

namespace Content.Shared._Impstation.Ledges;

/// <summary>
///this is kind of just turnstile system with all the access reading stuff trimmed out and the way collision is handled flipped around
///turnstile has one direction you're allowed to go through and blocks the rest
///ledge has one direction you're blocked
/// </summary>
public abstract partial class SharedLedgeSystem : EntitySystem
{
    [Dependency] private readonly SharedTransformSystem _transform = default!;
    [Dependency] private readonly EntityWhitelistSystem _entityWhitelist = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<LedgeComponent, PreventCollideEvent>(OnPreventCollide);
        SubscribeLocalEvent<LedgeComponent, EndCollideEvent>(OnEndCollide);
    }
    /// <summary>
    /// lets stuff through if it's currently going through or isn't whitelisted to interact and lets stuff through if its not traveling in the block direction
    /// </summary>
    private void OnPreventCollide(Entity<LedgeComponent> ent, ref PreventCollideEvent args)
    {
        if (args.Cancelled || !args.OurFixture.Hard || !args.OtherFixture.Hard)
            return;

        if (ent.Comp.CollideExceptions.Contains(args.OtherEntity) || _entityWhitelist.IsWhitelistFail(ent.Comp.InteractWhitelist, args.OtherEntity))
        {
            args.Cancelled = true;
            return;
        }

        if (!BlockDirection(ent, args.OtherEntity))
        {
            ent.Comp.CollideExceptions.Add(args.OtherEntity);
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

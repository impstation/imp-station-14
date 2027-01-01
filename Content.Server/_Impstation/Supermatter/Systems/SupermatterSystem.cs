using Content.Server.Singularity.Components;
using Content.Server.Singularity.EntitySystems;
using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.Supermatter;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Supermatter.Systems;
using Content.Shared.Database;
using Robust.Shared.Physics.Components;
using Robust.Shared.Random;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class SupermatterSystem : SharedSupermatterSystem
{
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly GravityWellSystem _gravityWell = default!;
    private EntityQuery<GravityWellComponent> _gravityWellQuery;
    private EntityQuery<PhysicsComponent> _physicsQuery;
    private EntityQuery<SinguloFoodComponent> _singuloFoodQuery;
    private EntityQuery<StagedThresholdComponent> _stagedThresholdQuery;

    /// <inheritdoc />
    public override void Initialize()
    {
        base.Initialize();

        InitializeAtmosDevice();
        InitializeDelamination();

        _gravityWellQuery = GetEntityQuery<GravityWellComponent>();
        _physicsQuery = GetEntityQuery<PhysicsComponent>();
        _singuloFoodQuery = GetEntityQuery<SinguloFoodComponent>();
        _stagedThresholdQuery = GetEntityQuery<StagedThresholdComponent>();

        SubscribeLocalEvent<SupermatterComponent, GravPulseEvent>(OnGravPulse);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<SupermatterComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (comp.DelaminationTime is { } delaminationTime
                && delaminationTime <= Timing.CurTime)
                Delaminate((uid, comp));
            else if (!comp.SuppressAnnouncements
                    && comp.AnnouncementTime <= Timing.CurTime)
                Announce((uid, comp));
        }
    }

    private void OnGravPulse(Entity<SupermatterComponent> ent, ref GravPulseEvent args)
    {
        if (!_gravityWellQuery.TryComp(ent, out var gravityWell))
            return;

        var absorbedMoles = ent.Comp.GasStorage.TotalMoles;
        var blend = Math.Clamp(absorbedMoles / SupermatterConstants.GravityMolesDivisor, 0f, 1f);

        var maxRange = MathHelper.Lerp(SupermatterConstants.GravityRangeStart,
                                        SupermatterConstants.GravityRangeEnd,
                                        blend);
        gravityWell.MaxRange = maxRange;

        var radialAcceleration = MathHelper.Lerp(SupermatterConstants.GravityRadialStart,
                                                SupermatterConstants.GravityRadialEnd,
                                                blend);
        gravityWell.BaseRadialAcceleration = radialAcceleration;

        var tangentialAcceleration = MathHelper.Lerp(SupermatterConstants.GravityTangentialStart,
                                                    SupermatterConstants.GravityTangentialEnd,
                                                    blend);
        gravityWell.BaseTangentialAcceleration = tangentialAcceleration;

        var maxPulse = MathHelper.Lerp(SupermatterConstants.GravityMaxPulseStart,
                                        SupermatterConstants.GravityMaxPulseEnd,
                                        blend);
        var nextPulse = _random.NextFloat(SupermatterConstants.GravityMinPulse, maxPulse);
        _gravityWell.SetPulsePeriod(ent, TimeSpan.FromSeconds(nextPulse), gravityWell);

        Audio.PlayPvs(ent.Comp.GravityWellSound, ent, ent.Comp.GravityWellSound.Params.WithMaxDistance(gravityWell.MaxRange));
    }

    protected override void AbsorbPower(Entity<SupermatterComponent> ent, EntityUid target, bool matterPower)
    {
        if (!ent.Comp.HasBeenPowered)
            LogFirstPower(ent, target);

        var power = 0f;
        if (MobStateQuery.HasComp(target))
            power += SupermatterConstants.CollisionMobBasePower;

        if (ProjectileQuery.TryComp(target, out var projectile))
            power += (float)projectile.Damage.GetTotal();
        else if (_physicsQuery.TryComp(target, out var physics))
            power += physics.Mass;

        if (_singuloFoodQuery.TryComp(target, out var singuloFood))
            ent.Comp.MatterPower += MathF.Pow(singuloFood.Energy, SupermatterConstants.CollisionSinguloFoodExponent) / SupermatterConstants.CollisionSinguloFoodDivisor;

        if (matterPower)
            ent.Comp.MatterPower += power;
        else
            StagedThreshold.ChangeCurrentValue(ent.Owner, power, SupermatterConstants.PowerKey);
    }

    private void LogFirstPower(Entity<SupermatterComponent> ent, EntityUid? trigger = null)
    {
        if (trigger != null)
            AdminLogger.Add(LogType.Unknown, LogImpact.Extreme, $"{ToPrettyString(ent):uid} was powered for the first time by {ToPrettyString(trigger):target} at {Transform(ent).Coordinates:coordinates}");
        else
            AdminLogger.Add(LogType.Unknown, LogImpact.Extreme, $"{ToPrettyString(ent):uid} was powered for the first time by gas mixture at {Transform(ent).Coordinates:coordinates}");

        ent.Comp.HasBeenPowered = true;
    }

    private SupermatterStatusType GetStatus(Entity<SupermatterComponent, StagedThresholdComponent> ent)
    {
        if (!StagedThreshold.TryGetCurrentThreshold((ent, ent.Comp2), out var threshold, SupermatterConstants.DamageKey))
            return SupermatterStatusType.Error;

        if (SupermatterConstants.StatusDamagedThresholds.TryGetValue(threshold, out var status))
            return status;

        if (ent.Comp1.GasStorage.Temperature > SupermatterConstants.StatusMinCautionTemperature)
            return SupermatterStatusType.Caution;

        if (StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.PowerKey) >= SupermatterConstants.StatusMinActivePower)
            return SupermatterStatusType.Normal;

        return SupermatterStatusType.Inactive;
    }
}

using Content.Server.Atmos.EntitySystems;
using Content.Server.Chat.Managers;
using Content.Server.Chat.Systems;
using Content.Server.GameTicking;
using Content.Server.Radio.EntitySystems;
using Content.Server.Singularity.Components;
using Content.Server.Singularity.EntitySystems;
using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.Supermatter;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Supermatter.Systems;
using Content.Shared.Atmos;
using Content.Shared.Database;
using Robust.Shared.Physics.Components;
using Robust.Shared.Random;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class SupermatterSystem : SharedSupermatterSystem
{
    [Dependency] private readonly IChatManager _chatManager = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly AtmosphereSystem _atmosphere = default!;
    [Dependency] private readonly ChatSystem _chat = default!;
    [Dependency] private readonly GameTicker _gameTicker = default!;
    [Dependency] private readonly GravityWellSystem _gravityWell = default!;
    [Dependency] private readonly RadioSystem _radio = default!;
    private EntityQuery<GravityWellComponent> _gravityWellQuery;
    private EntityQuery<PhysicsComponent> _physicsQuery;
    private EntityQuery<SinguloFoodComponent> _singuloFoodQuery;
    private EntityQuery<StagedThresholdComponent> _stagedThresholdQuery;
    private const float SinguloFoodPower = 3f;
    private const float SinguloFoodDivisor = 2f;
    private const float MinCautionTemperature = Atmospherics.T0C + SupermatterConstants.HeatPenaltyThreshold * 0.8f;
    private const float MinActivePower = 5f;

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

    private void OnGravPulse(Entity<SupermatterComponent> ent, ref GravPulseEvent args)
    {
        if (!_gravityWellQuery.TryComp(ent, out var gravityWell))
            return;

        var absorbedMoles = ent.Comp.GasStorage.TotalMoles;
        var blend = Math.Clamp(absorbedMoles / ent.Comp.MolesDivisor, 0f, 1f);

        var maxRange = MathHelper.Lerp(ent.Comp.MinRange, ent.Comp.MaxRange, blend);
        gravityWell.MaxRange = maxRange;

        var radialAcceleration = MathHelper.Lerp(ent.Comp.MinRadialAcceleration, ent.Comp.MaxRadialAcceleration, blend);
        gravityWell.BaseRadialAcceleration = radialAcceleration;

        var tangentialAcceleration = MathHelper.Lerp(ent.Comp.MinTangentialAcceleration, ent.Comp.MaxTangentialAcceleration, blend);
        gravityWell.BaseTangentialAcceleration = tangentialAcceleration;

        var maxPulse = MathHelper.Lerp(ent.Comp.LowMolesMaxPulseLength, ent.Comp.HighMolesMaxPulseLength, blend);
        var nextPulse = _random.NextFloat(ent.Comp.MinPulseLength, maxPulse);
        _gravityWell.SetPulsePeriod(ent, TimeSpan.FromSeconds(nextPulse), gravityWell);

        Audio.PlayPvs(ent.Comp.PullSound, ent, ent.Comp.PullSound.Params.WithMaxDistance(gravityWell.MaxRange));
    }

    protected override void AbsorbPower(Entity<SupermatterComponent> ent, EntityUid target, bool matterPower)
    {
        if (!ent.Comp.HasBeenPowered)
            LogFirstPower(ent, target);

        var power = 0f;
        if (MobStateQuery.HasComp(target))
            power += SupermatterConstants.BaseMobMatterPower;

        if (ProjectileQuery.TryComp(target, out var projectile))
            power += (float)projectile.Damage.GetTotal();
        else if (_physicsQuery.TryComp(target, out var physics))
            power += physics.Mass;

        if (_singuloFoodQuery.TryComp(target, out var singuloFood))
            ent.Comp.MatterPower += MathF.Pow(singuloFood.Energy, SinguloFoodPower) / SinguloFoodDivisor;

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

    private void UpdateSupermatterStatus(Entity<SupermatterComponent, StagedThresholdComponent?> ent)
    {
        if (!_stagedThresholdQuery.Resolve(ent, ref ent.Comp2))
            return;

        var newStatus = CalculateSupermatterStatus((ent, ent.Comp1, ent.Comp2));
        if (newStatus == ent.Comp1.Status)
            return;

        ent.Comp1.Status = newStatus;
    }

    private SupermatterStatusType CalculateSupermatterStatus(Entity<SupermatterComponent, StagedThresholdComponent> ent)
    {
        if (!StagedThreshold.TryGetCurrentThreshold((ent, ent.Comp2), out var threshold, SupermatterConstants.DamageKey))
            return SupermatterStatusType.Error;

        if (SupermatterConstants.DamagedThresholds.TryGetValue(threshold, out var status))
            return status;

        if (ent.Comp1.GasStorage.Temperature > MinCautionTemperature)
            return SupermatterStatusType.Caution;

        if (StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.PowerKey) >= MinActivePower)
            return SupermatterStatusType.Normal;

        return SupermatterStatusType.Inactive;
    }
}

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
using Robust.Shared.Audio;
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

    /// <inheritdoc />
    public override void Initialize()
    {
        base.Initialize();

        InitializeAtmosDevice();
        InitializeDelamination();

        _gravityWellQuery = GetEntityQuery<GravityWellComponent>();
        _physicsQuery = GetEntityQuery<PhysicsComponent>();
        _singuloFoodQuery = GetEntityQuery<SinguloFoodComponent>();

        SubscribeLocalEvent<SupermatterComponent, GravPulseEvent>(OnGravPulse);
    }

    // make constants or some sort of non hardcoded scaling, lerp?
    private void OnGravPulse(Entity<SupermatterComponent> ent, ref GravPulseEvent args)
    {
        if (!_gravityWellQuery.TryComp(ent, out var gravityWell))
            return;

        var absorbedMoles = ent.Comp.GasStorage.TotalMoles;
        gravityWell.MaxRange = Math.Clamp(absorbedMoles / 50f, 0.5f, 10f);
        gravityWell.BaseRadialAcceleration = Math.Clamp(absorbedMoles / 5f, 1f, 100f);
        gravityWell.BaseTangentialAcceleration = Math.Clamp(absorbedMoles / 10f, 0.1f, 50f);

        var randomPulse = 0.5f * _random.NextFloat(1f, 30f);

        // Weights nextPulse to be closer to 0.5 depending on amount of moles, otherwise randomPulse
        var nextPulse = Math.Clamp(randomPulse / (absorbedMoles / 150f), 0.5f, randomPulse);

        _gravityWell.SetPulsePeriod(ent, TimeSpan.FromSeconds(nextPulse), gravityWell);

        var audioParams = AudioParams.Default.WithMaxDistance(gravityWell.MaxRange);
        Audio.PlayPvs(ent.Comp.PullSound, ent, audioParams);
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
            power += MathF.Pow(singuloFood.Energy, 3f) / 2f; // make constants or a more clear curve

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
        if (!StagedThresholdQuery.Resolve(ent, ref ent.Comp2))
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

        if (ent.Comp1.GasStorage.Temperature > Atmospherics.T0C + SupermatterConstants.HeatPenaltyThreshold * 0.8)
            return SupermatterStatusType.Caution;

        if (StagedThreshold.GetCurrentValue((ent, ent.Comp2), SupermatterConstants.PowerKey) > 5)
            return SupermatterStatusType.Normal;

        return SupermatterStatusType.Inactive;
    }
}

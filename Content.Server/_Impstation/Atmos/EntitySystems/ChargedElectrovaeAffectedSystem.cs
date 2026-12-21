using Content.Server._Impstation.Atmos.Components;
using Content.Server.Administration.Logs;
using Content.Server.Electrocution;
using Content.Server.Power.Components;
using Content.Server.Power.EntitySystems;
using Content.Shared._Impstation.Atmos;
using Content.Shared.Database;
using Content.Shared.Mobs.Components;
using Content.Shared.Power;
using Content.Shared.Power.Components;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server._Impstation.Atmos.EntitySystems;

public sealed class ChargedElectrovaeAffectedSystem : EntitySystem
{
    [Dependency] private readonly IAdminLogManager _adminLog = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly BatterySystem _battery = default!;
    [Dependency] private readonly ElectrocutionSystem _electrocution = default!;
    [Dependency] private readonly PowerReceiverSystem _powerReceiver = default!;
    private static readonly TimeSpan TimeBeforeRemoval = TimeSpan.FromSeconds(2.5f);
    private const float ExpansionDecayConstant = 20f; // Controls how quickly we approach 2x capacity
    private const float ChargeRatePerIntensity = 400f; // Watts
    private const float LightningChanceMultiplier = 0.01f; // Multiplier used to convert intensity to the probability of a lightning strike per tick.
    private const int LightningBaseDamage = 5;
    private const int LightningDamagePerIntensity = 5;
    private const float LightningBaseStunSeconds = 1f;
    private const float LightningStunSecondsPerIntensity = 2f;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ChargedElectrovaeAffectedComponent, ComponentShutdown>(OnChargedElectrovaeAffectedShutdown);
        SubscribeLocalEvent<ChargedElectrovaeAffectedComponent, ComponentRemove>(OnChargedElectrovaeAffectedRemove);
        SubscribeLocalEvent<ChargedElectrovaeAffectedComponent, RefreshChargeRateEvent>(OnRefreshChargeRate);

        SubscribeLocalEvent<BatteryComponent, TileChargedElectrovaeEvent>(OnBatteryTileChargedElectrovae);
        SubscribeLocalEvent<ApcPowerReceiverComponent, TileChargedElectrovaeEvent>(OnPowerReceiverTileChargedElectrovae);
        SubscribeLocalEvent<MobStateComponent, TileChargedElectrovaeEvent>(OnMobTileChargedElectrovae);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<ChargedElectrovaeAffectedComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (_timing.CurTime >= comp.RemovalTime)
                RemCompDeferred<ChargedElectrovaeAffectedComponent>(uid);
        }
    }

    /// <summary>
    /// Handles cleanup when an entity is no longer affected by charged electrovae gas.
    /// Restores battery capacity and power requirements to their original states.
    /// </summary>
    private void OnChargedElectrovaeAffectedShutdown(Entity<ChargedElectrovaeAffectedComponent> ent, ref ComponentShutdown args)
    {
        // Restore battery capacity if this entity had it expanded
        if (TryComp<BatteryComponent>(ent, out var battery))
            RestoreBatteryCapacity((ent, battery, ent.Comp));

        // Restore power requirements if this entity had them bypassed
        if (ent.Comp.OriginalNeedsPower is { } needsPower && TryComp<ApcPowerReceiverComponent>(ent, out var receiver))
        {
            _powerReceiver.SetNeedsPower(ent, needsPower, receiver);
            ent.Comp.OriginalNeedsPower = null;
        }
    }

    /// <summary>
    /// Restores battery capacity to its original value before charged electrovae expansion.
    /// Clears the stored original capacity after restoration.
    /// </summary>
    private void RestoreBatteryCapacity(Entity<BatteryComponent, ChargedElectrovaeAffectedComponent> ent)
    {
        if (ent.Comp2.OriginalBatteryMaxCharge is { } originalMaxCharge)
        {
            _battery.SetMaxCharge((ent, ent.Comp1), originalMaxCharge);
            ent.Comp2.OriginalBatteryMaxCharge = null;
        }
    }

    private void OnChargedElectrovaeAffectedRemove(Entity<ChargedElectrovaeAffectedComponent> ent, ref ComponentRemove args)
    {
        // We use ComponentRemove to make sure this component no longer subscribes to the refresh event.
        if (ent.Comp.ChargeRate != 0f)
            _battery.RefreshChargeRate(ent.Owner);
    }

    /// <summary>
    /// Handles charge rate refresh for batteries in charged electrovae gas.
    /// </summary>
    private void OnRefreshChargeRate(Entity<ChargedElectrovaeAffectedComponent> ent, ref RefreshChargeRateEvent args)
    {
        args.NewChargeRate += ent.Comp.ChargeRate;
    }

    /// <summary>
    /// Processes a battery in charged electrovae gas.
    /// Expands battery capacity asymptotically and refreshes charge rate for batteries.
    /// </summary>
    private void OnBatteryTileChargedElectrovae(Entity<BatteryComponent> ent, ref TileChargedElectrovaeEvent args)
    {
        var affectedComp = EnsureComp<ChargedElectrovaeAffectedComponent>(ent);
        affectedComp.RemovalTime = _timing.CurTime + TimeBeforeRemoval;
        ExpandBatteryCapacity((ent, ent.Comp, affectedComp), args.ChargedMoles);
        UpdateChargeRate((ent, ent.Comp, affectedComp), args.Intensity);
    }

    /// <summary>
    /// Expands battery capacity based on charged electrovae gas concentration.
    /// Uses an asymptotic exponential curve that approaches 2x capacity at high concentrations.
    /// Formula: multiplier = 1 + (1 - e^(-moles/20))
    /// At 20 moles: 1.63x, 40 moles: 1.86x, 80 moles: 1.98x, 200 moles: 1.9999x
    /// </summary>
    private void ExpandBatteryCapacity(
        Entity<BatteryComponent, ChargedElectrovaeAffectedComponent> ent,
        float chargedMoles)
    {
        if (ent.Comp2.OriginalBatteryMaxCharge == null)
        {
            ent.Comp2.OriginalBatteryMaxCharge = ent.Comp1.MaxCharge;

            _adminLog.Add(LogType.AtmosPowerChanged,
                LogImpact.Low,
                $"Battery {ToPrettyString(ent)} capacity expanded by charged electrovae from {ent.Comp1.MaxCharge:F0}J to potentially 2x");
        }

        // Calculate expansion multiplier using asymptotic curve
        var expansionMultiplier = 1f + (1f - MathF.Exp(-chargedMoles / ExpansionDecayConstant));

        var newMaxCharge = ent.Comp2.OriginalBatteryMaxCharge.Value * expansionMultiplier;
        _battery.SetMaxCharge((ent, ent.Comp1), newMaxCharge);
    }

    /// <summary>
    /// Updates charge rate based on gas concentration and intensity if electrovae charge rate has changed.
    /// </summary>
    private void UpdateChargeRate(Entity<BatteryComponent, ChargedElectrovaeAffectedComponent> ent, float intensity)
    {
        var chargeRate = intensity * ChargeRatePerIntensity;
        if (MathHelper.CloseToPercent(ent.Comp2.ChargeRate, chargeRate))
            return;

        ent.Comp2.ChargeRate = chargeRate;
        _battery.RefreshChargeRate((ent, ent.Comp1));
    }

    /// <summary>
    /// Applies power to a machine from charged electrovae gas.
    /// This bypasses normal APC power requirements.
    /// </summary>
    private void OnPowerReceiverTileChargedElectrovae(Entity<ApcPowerReceiverComponent> ent, ref TileChargedElectrovaeEvent args)
    {
        var affectedComp = EnsureComp<ChargedElectrovaeAffectedComponent>(ent);
        affectedComp.RemovalTime = _timing.CurTime + TimeBeforeRemoval;
        // Store original value before bypassing
        affectedComp.OriginalNeedsPower ??= ent.Comp.NeedsPower;
        _powerReceiver.SetNeedsPower(ent, false, ent.Comp);
    }

    private void OnMobTileChargedElectrovae(Entity<MobStateComponent> ent, ref TileChargedElectrovaeEvent args)
    {
        var strikeChance = args.Intensity * LightningChanceMultiplier;
        if (_random.Prob(strikeChance))
            ApplyLightningStrike(ent, args.Intensity);
    }

    /// <summary>
    /// Applies a lightning strike to an entity from charged electrovae
    /// </summary>
    private void ApplyLightningStrike(EntityUid target, float intensity)
    {
        // Scale damage and stun time based on intensity
        var damage = (int)(LightningBaseDamage + intensity * LightningDamagePerIntensity);
        var stunTime = TimeSpan.FromSeconds(LightningBaseStunSeconds + intensity * LightningStunSecondsPerIntensity);

        _electrocution.TryDoElectrocution(
            target,
            null,
            damage,
            stunTime,
            refresh: true,
            siemensCoefficient: 1f,
            ignoreInsulation: false
        );
    }
}

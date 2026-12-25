using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared._Impstation.Vision.Components;
using Content.Shared.Administration.Logs;
using Content.Shared.Atmos;
using Content.Shared.Database;
using Content.Shared.DeviceLinking;
using Content.Shared.EntityEffects;
using Content.Shared.Examine;
using Content.Shared.Ghost;
using Content.Shared.Mobs.Components;
using Content.Shared.Storage.Components;
using JetBrains.Annotations;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Shared._Impstation.Supermatter.Systems;

/// <summary>
/// This handles the processing for Supermatter Crystals
/// </summary>
public abstract partial class SharedSupermatterSystem : EntitySystem
{
    [Dependency] protected readonly SharedContainerSystem Container = default!;
    [Dependency] protected readonly SharedEntityEffectsSystem Effects = default!;
    [Dependency] protected readonly EntityLookupSystem EntityLookup = default!;
    [Dependency] protected readonly SharedDeviceLinkSystem Link = default!;
    [Dependency] protected readonly SharedMapSystem Map = default!;
    [Dependency] protected readonly IRobustRandom Random = default!;
    [Dependency] protected readonly IGameTiming Timing = default!;
    [Dependency] protected readonly IPrototypeManager PrototypeManager = default!;
    [Dependency] protected readonly ISharedAdminLogManager AdminLogger = default!;

    protected EntityQuery<GhostComponent> GhostQuery;
    protected EntityQuery<DeviceLinkSourceComponent> LinkQuery;
    protected EntityQuery<PsychologicalSoothingReceiverComponent> PsyReceiversQuery;
    protected EntityQuery<SupermatterComponent> SupermatterQuery;
    protected EntityQuery<InsideEntityStorageComponent> InsideEntityStorageQuery;

    protected override string SawmillName => "supermatter";

    // IMP TODO: will get changed to use staged threshold sys in future
    [PublicAPI]
    public SupermatterStatusType CalculateSupermatterStatus(Entity<SupermatterComponent?> ent)
    {
        if (!SupermatterQuery.Resolve(ent, ref ent.Comp) || ent.Comp.GasStorage is null)
            return SupermatterStatusType.Error;

        if (ent.Comp.IsDelaminating || ent.Comp.Damage >= ent.Comp.DamageDelaminationThreshold)
            return SupermatterStatusType.Delaminating;

        if (ent.Comp.Damage >= ent.Comp.DamageEmergencyThreshold)
            return SupermatterStatusType.Emergency;

        if (ent.Comp.Damage >= ent.Comp.DamageDangerThreshold)
            return SupermatterStatusType.Danger;

        if (ent.Comp.Damage >= ent.Comp.DamageWarningThreshold)
            return SupermatterStatusType.Warning;

        if (ent.Comp.GasStorage.Temperature > Atmospherics.T0C + SupermatterConstants.HeatPenaltyThreshold * 0.8)
            return SupermatterStatusType.Caution;

        if (ent.Comp.Power > 5)
            return SupermatterStatusType.Normal;

        return SupermatterStatusType.Inactive;
    }

    // IMP TODO: switched to reading staged threshold or make a method in staged threshold probably
    /// <summary>
    /// Returns the integrity rounded to hundreds, e.g. 100.00%
    /// </summary>
    [PublicAPI]
    public float GetIntegrity(Entity<SupermatterComponent?> ent)
    {
        if (!SupermatterQuery.Resolve(ent, ref ent.Comp))
            return 0f;

        var integrity = ent.Comp.Damage / ent.Comp.DamageDelaminationThreshold;
        integrity = (float)Math.Round(100 - integrity * 100, 2);
        integrity = integrity < 0 ? 0 : integrity;
        return integrity;
    }

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        InitializeCollision();
        InitializeCosmetic();

        GhostQuery = GetEntityQuery<GhostComponent>();
        LinkQuery = GetEntityQuery<DeviceLinkSourceComponent>();
        PsyReceiversQuery = GetEntityQuery<PsychologicalSoothingReceiverComponent>();
        SupermatterQuery = GetEntityQuery<SupermatterComponent>();
        InsideEntityStorageQuery = GetEntityQuery<InsideEntityStorageComponent>();

        SubscribeLocalEvent<SupermatterComponent, MapInitEvent>(OnMapInit);
        SubscribeLocalEvent<SupermatterComponent, ExaminedEvent>(OnExamine);

        SubscribeLocalEvent<SupermatterComponent, SupermatterDelaminationEvent>(OnSupermatterDelamination);

        SubscribeLocalEvent<SupermatterHallucinationImmuneComponent, ObserverGrantedComponents>(OnObserverGrantedComponents);
    }

    public override void Update(float frameTime)
    {
        var query = EntityQueryEnumerator<SupermatterComponent>();

        while (query.MoveNext(out var uid, out var sm))
        {
            if (Paused(uid)) continue;

            if (sm.DelaminationTime is { } delaminationTime && delaminationTime <= Timing.CurTime)
            {
                var ev = new SupermatterDelaminationEvent();
                RaiseLocalEvent(uid, ref ev, true);
                continue;
            }

            UpdateSupermatter((uid, sm), frameTime);
        }

        base.Update(frameTime);
    }

    private void OnSupermatterDelamination(Entity<SupermatterComponent> ent, ref SupermatterDelaminationEvent args)
    {
        if (!PrototypeManager.Resolve(ent.Comp.PreferredDelamination, out var delam))
        {
            AdminLogger.Add(LogType.Unknown, LogImpact.Extreme, $"{ToPrettyString(ent):uid} failed to choose a delamination type and was deleted at {Transform(ent).Coordinates:coordinates}");

            PredictedQueueDel(ent);
            return;
        }

        AdminLogger.Add(LogType.Unknown, LogImpact.Medium, $"{ToPrettyString(ent):uid} delaminated with type {ent.Comp.PreferredDelamination} at {Transform(ent).Coordinates:coordinates}");
        OnDelamination(ent, delam);

        var query = EntityQueryEnumerator<MobStateComponent>();
        while (query.MoveNext(out var uid, out _))
        {
            if (InsideEntityStorageQuery.HasComp(uid))
                continue;

            Effects.ApplyEffects(uid, delam.MobEffects);
        }

        Effects.ApplyEffects(ent, delam.SupermatterEffects);

        // Not every delamination will automatically destroy the supermatter.
        // So we're going to queue it for deletion just to be sure.
        PredictedQueueDel(ent);
    }

    // TODO: move to shared once upstream shared gamerule system is here
    protected virtual void OnDelamination(Entity<SupermatterComponent> ent, SupermatterDelaminationPrototype delam) { }

    private void UpdateSupermatter(Entity<SupermatterComponent> ent, float frameTime)
    {
        // IMP TODO: this probably should get reworked after staged thresholds
        if (ent.Comp.AnnounceNext is { } next && Timing.CurTime >= next)
        {
            SetNextAnnouncementTime(ent.AsNullable());

            var ev = new SupermatterAnnouncementEvent();
            RaiseLocalEvent(ent, ref ev, true);
        }
    }

    protected void SetNextAnnouncementTime(Entity<SupermatterComponent?> ent)
    {
        if (!SupermatterQuery.Resolve(ent, ref ent.Comp))
            return;

        ent.Comp.AnnounceNext = Timing.CurTime + GetAnnouncementDelay(ent);
        Dirty(ent);
    }

    private TimeSpan GetAnnouncementDelay(Entity<SupermatterComponent?> ent)
    {
        if (!SupermatterQuery.Resolve(ent, ref ent.Comp))
            return TimeSpan.Zero;

        if (ent.Comp.DelaminationTime is not { } delamTime)
            return ent.Comp.AnnounceInterval;

        var secondsRemaining = delamTime.TotalSeconds - Timing.CurTime.TotalSeconds;

        return secondsRemaining switch
        {
            > 30 => TimeSpan.FromSeconds(10),
            > 5 => TimeSpan.FromSeconds(5),
            <= 5 => TimeSpan.FromSeconds(1),
            _ => ent.Comp.AnnounceInterval
        };
    }

    protected static bool CheckDelaminationRequirements(Entity<SupermatterComponent> ent, SupermatterDelaminationRequirements req)
    {
        if (req.MinPower is { } minPower && ent.Comp.Power < minPower)
            return false;

        if (req.MaxPower is { } maxPower && ent.Comp.Power > maxPower)
            return false;

        var absorbedMoles = ent.Comp.GasStorage?.TotalMoles ?? 0;

        if (req.MinMoles is { } minMoles && absorbedMoles < minMoles)
            return false;

        if (req.MaxMoles is { } maxMoles && absorbedMoles > maxMoles)
            return false;

        if (req.GasRatio is { Count: > 0 })
        {
            if (ent.Comp.GasStorage is not { } gasStorage)
                return false;

            foreach (var (gas, minRatio) in req.GasRatio)
            {
                if (gasStorage.GetMoles(gas) / absorbedMoles >= minRatio)
                    continue;

                return false;
            }
        }

        return true;
    }

    protected void LogFirstPower(Entity<SupermatterComponent> ent, EntityUid? target = null)
    {
        if (target != null)
            AdminLogger.Add(LogType.Unknown, LogImpact.Extreme, $"{ToPrettyString(ent):uid} was powered for the first time by {ToPrettyString(target):target} at {Transform(ent).Coordinates:coordinates}");
        else
            AdminLogger.Add(LogType.Unknown, LogImpact.Extreme, $"{ToPrettyString(ent):uid} was powered for the first time by gas mixture at {Transform(ent).Coordinates:coordinates}");

        ent.Comp.HasBeenPowered = true;
        Dirty(ent);
    }

    private void OnExamine(EntityUid uid, SupermatterComponent sm, ref ExaminedEvent args)
    {
        // This is for ghosts only, because alive players should just use the console.
        if (GhostQuery.HasComp(args.Examiner) && args.IsInDetailsRange)
            args.PushMarkup(Loc.GetString("supermatter-examine-integrity", ("integrity", GetIntegrity((uid, sm)).ToString("0.00"))));
    }

    private void OnMapInit(EntityUid uid, SupermatterComponent sm, MapInitEvent args)
    {
        Ambient.SetAmbience(uid, true);

        // Invoke the inactive port on map init for any pre-mapped setups.
        if (LinkQuery.HasComp(uid) && sm.SignalPorts.TryGetValue(SupermatterStatusType.Inactive, out var port))
            Link.InvokePort(uid, port);
    }

    /// <summary>
    /// Prevents the observing mob from being granted components by a <see cref="GrantComponentsOnObservationComponent"/> if the source is a supermatter.
    /// </summary>
    private void OnObserverGrantedComponents(Entity<SupermatterHallucinationImmuneComponent> ent, ref ObserverGrantedComponents args)
    {
        // We are already canceled, or the source is not a supermatter. Either case we don't need to intervene.
        if (args.Cancelled || !SupermatterQuery.HasComp(args.Source))
            return;

        args.Cancel();
    }
}

using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.Administration.Logs;
using Content.Shared.Atmos;
using Content.Shared.Database;
using Content.Shared.Examine;
using Content.Shared.Ghost;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared._Impstation.Supermatter.Systems;

/// <summary>
/// This handles the processing for Supermatter Crystals
/// </summary>
public abstract partial class SharedSupermatterSystem : EntitySystem
{
    [Dependency] protected readonly IGameTiming Timing = default!;
    [Dependency] protected readonly IPrototypeManager PrototypeManager = default!;
    [Dependency] protected readonly ISharedAdminLogManager AdminLogger = default!;
    [Dependency] protected readonly SharedAudioSystem Audio = default!;
    [Dependency] protected readonly StagedThresholdSystem StagedThreshold = default!;
    private EntityQuery<StagedThresholdComponent> _stagedThresholdQuery;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        InitializeAnnouncements();
        InitializeCollision();
        InitializeDelamination();

        _stagedThresholdQuery = GetEntityQuery<StagedThresholdComponent>();

        SubscribeLocalEvent<SupermatterComponent, StagedThresholdChangedEvent>(OnStagedThresholdChanged);
        SubscribeLocalEvent<SupermatterComponent, ExaminedEvent>(OnExamine);
    }

    private void OnStagedThresholdChanged(Entity<SupermatterComponent> ent, ref StagedThresholdChangedEvent args)
    {
        if (args.Key != SupermatterConstants.DamageKey)
            return;

        var oldStatus = ent.Comp.Status;
        ent.Comp.Status = CalculateSupermatterStatus(ent);

        if (ent.Comp.Status == SupermatterStatusType.Delaminating)
        {
            // Start the delamination process
            ent.Comp.DelaminationTime = Timing.CurTime + ent.Comp.DelaminationDelay;

            var ev = new SupermatterDelaminationStartedEvent();
            RaiseLocalEvent(ent, ref ev);
        }
        else if (oldStatus == SupermatterStatusType.Delaminating)
        {
            // Cancel the delamination process
            ent.Comp.DelaminationTime = null;

            var ev = new SupermatterDelaminationCancelledEvent();
            RaiseLocalEvent(ent, ref ev);
        }

        Dirty(ent);
    }

    protected SupermatterStatusType CalculateSupermatterStatus(Entity<SupermatterComponent> ent)
    {
        if (!_stagedThresholdQuery.TryComp(ent, out var stagedThreshold))
            return SupermatterStatusType.Error;

        if (!stagedThreshold.CurrentStagedThresholds.TryGetValue(SupermatterConstants.DamageKey, out var threshold))
            return SupermatterStatusType.Error;

        if (SupermatterConstants.DamagedThresholds.TryGetValue(threshold, out var status))
            return status;

        if (ent.Comp.GasStorage == null)
            return SupermatterStatusType.Error;

        if (ent.Comp.GasStorage.Temperature > Atmospherics.T0C + SupermatterConstants.HeatPenaltyThreshold * 0.8)
            return SupermatterStatusType.Caution;

        if (ent.Comp.Power > 5)
            return SupermatterStatusType.Normal;

        return SupermatterStatusType.Inactive;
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

    private void OnExamine(Entity<SupermatterComponent> ent, ref ExaminedEvent args)
    {
        // This is for ghosts only, because alive players should just use the console.
        if (!args.IsInDetailsRange || !HasComp<GhostComponent>(args.Examiner)) // IMP TODO mabye make this a entity whitelist
            return;

        args.PushMarkup(Loc.GetString("supermatter-examine-integrity", ("integrity", GetIntegrity(ent.AsNullable()).ToString("0.00"))));
    }
}

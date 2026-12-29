using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.StagedThreshold.Systems.Threshold;
using Content.Shared._Impstation.StagedThreshold.Systems.Value;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.Administration.Logs;
using Content.Shared.Examine;
using Content.Shared.Ghost;
using Content.Shared.Mobs.Components;
using Content.Shared.Projectiles;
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
    protected EntityQuery<MobStateComponent> MobStateQuery;
    protected EntityQuery<ProjectileComponent> ProjectileQuery;
    protected EntityQuery<StagedThresholdComponent> StagedThresholdQuery;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        InitializeCollision();

        MobStateQuery = GetEntityQuery<MobStateComponent>();
        ProjectileQuery = GetEntityQuery<ProjectileComponent>();
        StagedThresholdQuery = GetEntityQuery<StagedThresholdComponent>();

        SubscribeLocalEvent<SupermatterComponent, ExaminedEvent>(OnExamine);
        SubscribeLocalEvent<SupermatterComponent, BeforeSpamEmitIntervalOnValueEvent>(OnBeforeSpamEmitIntervalOnValue);
        SubscribeLocalEvent<SupermatterComponent, PeriodicStagedThresholdEvent>(OnPeriodicStagedThreshold);
    }

    private void OnExamine(Entity<SupermatterComponent> ent, ref ExaminedEvent args)
    {
        // This is for ghosts only, because alive players should just use the console.
        if (!args.IsInDetailsRange || !HasComp<GhostComponent>(args.Examiner)) // IMP TODO mabye make this a entity whitelist
            return;

        args.PushMarkup(Loc.GetString("supermatter-examine-integrity", ("integrity", GetIntegrity(ent.AsNullable()).ToString("0.00"))));
    }

    private void OnBeforeSpamEmitIntervalOnValue(Entity<SupermatterComponent> ent, ref BeforeSpamEmitIntervalOnValueEvent args)
    {
        if (args.Key != SupermatterConstants.PowerKey)
            return;

        var damage = StagedThreshold.GetCurrentValue(ent.Owner, SupermatterConstants.DamageKey);
        args.Scalar *= damage / SupermatterConstants.AccentSoundDamageDivisor;
    }

    private void OnPeriodicStagedThreshold(Entity<SupermatterComponent> ent, ref PeriodicStagedThresholdEvent args)
    {
        if (ent.Comp.DelaminationTime is { } delamTime)
            args.PeriodicInterval = GetAnnouncementDelay(ent, delamTime);

        OnPeriodicStagedThreshold(ent);
    }

    protected virtual void OnPeriodicStagedThreshold(Entity<SupermatterComponent> ent) { }

    private TimeSpan GetAnnouncementDelay(Entity<SupermatterComponent> ent, TimeSpan delamTime)
    {
        var secondsRemaining = delamTime.TotalSeconds - Timing.CurTime.TotalSeconds;

        return secondsRemaining switch
        {
            > 30 => TimeSpan.FromSeconds(10),
            > 5 => TimeSpan.FromSeconds(5),
            <= 5 => TimeSpan.FromSeconds(1),
            _ => TimeSpan.FromSeconds(60) // edit all this to be simpler or mabye even use a const list
        };
    }
}

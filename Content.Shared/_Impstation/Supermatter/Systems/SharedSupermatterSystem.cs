using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.StagedThreshold.Systems.Threshold;
using Content.Shared._Impstation.StagedThreshold.Systems.Value;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared.Administration.Logs;
using Content.Shared.Examine;
using Content.Shared.Ghost;
using Content.Shared.Mobs.Components;
using Content.Shared.Popups;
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
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    protected EntityQuery<MobStateComponent> MobStateQuery;
    protected EntityQuery<ProjectileComponent> ProjectileQuery;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        InitializeCollision();
        InitializeDestabilizer();

        MobStateQuery = GetEntityQuery<MobStateComponent>();
        ProjectileQuery = GetEntityQuery<ProjectileComponent>();

        SubscribeLocalEvent<SupermatterComponent, ExaminedEvent>(OnExamine);
        SubscribeLocalEvent<SupermatterComponent, BeforeSpamEmitIntervalOnValueEvent>(OnBeforeSpamEmitIntervalOnValue);
        SubscribeLocalEvent<SupermatterComponent, PeriodicStagedThresholdEvent>(OnPeriodicStagedThreshold);
    }

    private void OnExamine(Entity<SupermatterComponent> ent, ref ExaminedEvent args)
    {
        // This is for ghosts only, because alive players should just use the console.
        if (!args.IsInDetailsRange || !HasComp<GhostComponent>(args.Examiner))
            return;

        args.PushMarkup(Loc.GetString("supermatter-examine-integrity", ("integrity", GetIntegrity(ent.AsNullable()).ToString("0.00"))));
    }

    private void OnBeforeSpamEmitIntervalOnValue(Entity<SupermatterComponent> ent, ref BeforeSpamEmitIntervalOnValueEvent args)
    {
        if (args.Key != SupermatterConstants.PowerKey)
            return;

        var damage = StagedThreshold.GetCurrentValue(ent.Owner, SupermatterConstants.DamageKey);
        args.Blend *= damage / SupermatterConstants.AccentSoundDamageDivisor;
    }

    private void OnPeriodicStagedThreshold(Entity<SupermatterComponent> ent, ref PeriodicStagedThresholdEvent args)
    {
        if (ent.Comp.DelaminationTime is { } delamTime)
            args.PeriodicInterval = GetDelaminationAnnouncementDelay(delamTime);

        OnPeriodicStagedThreshold(ent);
    }

    private TimeSpan GetDelaminationAnnouncementDelay(TimeSpan delamTime)
    {
        var seconds = delamTime.TotalSeconds - Timing.CurTime.TotalSeconds;

        return seconds switch
        {
            > 30 => TimeSpan.FromSeconds(10),
            > 5 => TimeSpan.FromSeconds(5),
            _ => TimeSpan.FromSeconds(1),
        };
    }

    protected virtual void OnPeriodicStagedThreshold(Entity<SupermatterComponent> ent) { }
}

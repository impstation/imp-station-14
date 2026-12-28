using System.Diagnostics.CodeAnalysis;
using System.Text;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared.Database;
using Content.Shared.EntityEffects;
using Content.Shared.Mobs.Components;
using Content.Shared.Storage.Components;

namespace Content.Shared._Impstation.Supermatter.Systems;

public abstract partial class SharedSupermatterSystem
{
    [Dependency] private readonly SharedEntityEffectsSystem _effects = default!;
    private EntityQuery<InsideEntityStorageComponent> _insideEntityStorageQuery;

    private void InitializeDelamination()
    {
        _insideEntityStorageQuery = GetEntityQuery<InsideEntityStorageComponent>();

        SubscribeLocalEvent<SupermatterComponent, SupermatterDelaminationEvent>(OnSupermatterDelamination);
        SubscribeLocalEvent<SupermatterComponent, SupermatterDelaminationStartedEvent>(OnSupermatterDelaminationStarted);
        SubscribeLocalEvent<SupermatterComponent, SupermatterDelaminationCancelledEvent>(OnSupermatterDelaminationCancelled);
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
        }

        base.Update(frameTime);
    }

    /// <summary>
    /// Decide on how to delaminate.
    /// </summary>
    protected bool TryChooseDelaminationPrototype(Entity<SupermatterComponent> ent, [NotNullWhen(true)] out SupermatterDelaminationPrototype? proto)
    {
        if (PrototypeManager.Resolve(ent.Comp.ForcedDelamination, out var forcedDelam))
        {
            proto = forcedDelam;
            return true;
        }

        foreach (var id in ent.Comp.EnabledDelaminations)
        {
            if (!PrototypeManager.Resolve(id, out var delam))
                continue;

            if (CheckDelaminationRequirements(ent, delam.Requirements))
            {
                proto = delam;
                return true;
            }
        }

        if (PrototypeManager.Resolve(ent.Comp.DefaultDelamination, out var defaultDelam))
        {
            proto = defaultDelam;
            return true;
        }

        proto = null;
        return false;
    }

    private static bool CheckDelaminationRequirements(Entity<SupermatterComponent> ent, SupermatterDelaminationRequirements req)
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

    private void OnSupermatterDelaminationStarted(Entity<SupermatterComponent> ent, ref SupermatterDelaminationStartedEvent args)
    {
        if (!PrototypeManager.Resolve(ent.Comp.PreferredDelamination, out var delam))
            return;

        AdminLogger.Add(LogType.Unknown, LogImpact.Medium, $"{ToPrettyString(ent):uid} delamination started with type {delam.ID}");

        var name = Name(ent);
        var sb = new StringBuilder();
        sb.AppendLine(Loc.GetString(delam.Message ?? "supermatter-delam-generic",
            ("typeUpper", name.ToUpper()),
            ("type", name)));
        sb.Append(Loc.GetString("supermatter-time-before-delam", ("time", ent.Comp.DelaminationDelay.TotalSeconds)));

        SendSupermatterAnnouncement(ent, sb.ToString(), true);
    }

    private void OnSupermatterDelaminationCancelled(Entity<SupermatterComponent> ent, ref SupermatterDelaminationCancelledEvent args)
    {
        AdminLogger.Add(LogType.Unknown, LogImpact.Medium, $"{ToPrettyString(ent):uid} delamination cancelled");

        var integrity = GetIntegrity(ent.AsNullable()).ToString("0.00");
        SendSupermatterAnnouncement(ent, Loc.GetString("supermatter-delam-cancel", ("integrity", integrity)), true);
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
            if (_insideEntityStorageQuery.HasComp(uid))
                continue;

            _effects.ApplyEffects(uid, delam.MobEffects);
        }

        _effects.ApplyEffects(ent, delam.SupermatterEffects);

        // Not every delamination will automatically destroy the supermatter.
        // So we're going to queue it for deletion just to be sure.
        PredictedQueueDel(ent);
    }

    // TODO: move to shared once upstream shared gamerule system is here
    protected virtual void OnDelamination(Entity<SupermatterComponent> ent, SupermatterDelaminationPrototype delam) { }
}

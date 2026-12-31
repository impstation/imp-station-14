using System.Text;
using Content.Server.Chat.Managers;
using Content.Server.GameTicking;
using Content.Shared._Impstation.StagedThreshold;
using Content.Shared._Impstation.Supermatter;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared.Atmos;
using Content.Shared.Chat;
using Content.Shared.Database;
using Content.Shared.EntityEffects;
using Content.Shared.GameTicking.Components;
using Content.Shared.Mobs.Components;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class SupermatterSystem
{
    [Dependency] private readonly IChatManager _chatManager = default!;
    [Dependency] private readonly SharedEntityEffectsSystem _entityEffects = default!;
    [Dependency] private readonly GameTicker _gameTicker = default!;

    private void InitializeDelamination()
    {
        SubscribeLocalEvent<SupermatterComponent, CurrentThresholdChangedEvent>(OnCurrentThresholdChanged);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<SupermatterComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (comp.DelaminationTime is not { } delaminationTime
                || delaminationTime > Timing.CurTime)
                continue;

            Delaminate((uid, comp));
        }
    }

    protected override void OnDestabilizerDoAfter(List<EntProtoId<GameRuleComponent>> gameRules)
    {
        foreach (var gameRule in gameRules)
            _gameTicker.StartGameRule(gameRule);
    }

    private void OnCurrentThresholdChanged(Entity<SupermatterComponent> ent, ref CurrentThresholdChangedEvent args)
    {
        if (args.Key != SupermatterConstants.DamageKey)
            return;

        if (!_stagedThresholdQuery.TryComp(ent, out var stagedThreshold))
            return;

        var oldStatus = ent.Comp.Status;
        ent.Comp.Status = GetStatus((ent, ent.Comp, stagedThreshold));

        if (ent.Comp.Status == SupermatterStatusType.Delaminating)
            StartDelamination(ent);
        else if (oldStatus == SupermatterStatusType.Delaminating)
            CancelDelamination(ent);
    }

    private void StartDelamination(Entity<SupermatterComponent> ent)
    {
        ent.Comp.PreferredDelamination = GetPreferredDelamination(ent, StagedThreshold.GetCurrentValue(ent.Owner, SupermatterConstants.PowerKey));
        ent.Comp.DelaminationTime = Timing.CurTime + ent.Comp.DelaminationDelay;
        Dirty(ent);

        if (!PrototypeManager.Resolve(ent.Comp.PreferredDelamination, out var delam))
            return;

        AdminLogger.Add(LogType.Unknown, LogImpact.Medium, $"{ToPrettyString(ent):uid} delamination started with type {delam.ID}");

        var name = Name(ent);
        var sb = new StringBuilder();
        sb.AppendLine(Loc.GetString(delam.DelaminationAnnouncementMessage ?? "supermatter-delam-generic",
            ("typeUpper", name.ToUpper()),
            ("type", name)));
        sb.Append(Loc.GetString("supermatter-time-before-delam", ("seconds", ent.Comp.DelaminationDelay.TotalSeconds)));

        SendSupermatterAnnouncement(ent, sb.ToString(), true);
    }

    private void CancelDelamination(Entity<SupermatterComponent> ent)
    {
        ent.Comp.DelaminationTime = null;
        Dirty(ent);

        AdminLogger.Add(LogType.Unknown, LogImpact.Medium, $"{ToPrettyString(ent):uid} delamination cancelled");

        var integrity = GetIntegrity(ent.AsNullable()).ToString("0.00");
        SendSupermatterAnnouncement(ent, Loc.GetString("supermatter-delam-cancel", ("integrity", integrity)), true, true);
    }

    private void Delaminate(Entity<SupermatterComponent> ent)
    {
        if (!PrototypeManager.Resolve(ent.Comp.PreferredDelamination, out var delam))
        {
            AdminLogger.Add(LogType.Unknown, LogImpact.Extreme, $"{ToPrettyString(ent):uid} failed to choose a delamination type and was deleted at {Transform(ent).Coordinates:coordinates}");
            _chatManager.SendAdminAlert($"{ToPrettyString(ent):uid} failed to choose a delamination type and was deleted");

            QueueDel(ent);
            return;
        }

        AdminLogger.Add(LogType.Unknown, LogImpact.Medium, $"{ToPrettyString(ent):uid} delaminated with type {ent.Comp.PreferredDelamination} at {Transform(ent).Coordinates:coordinates}");
        _chatManager.SendAdminAlert($"{ToPrettyString(ent):uid} delaminated with type {ent.Comp.PreferredDelamination} at {Transform(ent).Coordinates:coordinates}");

        var message = Loc.GetString(delam.DelaminationPlayerMessage ?? "supermatter-delam-player");
        var wrappedMessage = Loc.GetString("chat-manager-server-wrap-message", ("message", message));

        // Send the reality distortion message to every player
        _chatManager.ChatMessageToAll(
            ChatChannel.Server,
            message,
            wrappedMessage,
            ent,
            false,
            true,
            Color.Red);

        // Play the reality distortion sound for every player
        Audio.PlayGlobal(ent.Comp.DelaminationSound, Filter.Broadcast(), true);

        foreach (var gameRule in delam.GameRules)
            _gameTicker.StartGameRule(gameRule);

        var query = EntityQueryEnumerator<MobStateComponent>();
        while (query.MoveNext(out var uid, out _))
            _entityEffects.ApplyEffects(uid, delam.MobEffects);

        _entityEffects.ApplyEffects(ent, delam.SupermatterEffects);

        // Not every delamination will automatically destroy the supermatter.
        // So we're going to queue it for deletion just to be sure.
        QueueDel(ent);
    }

    /// <summary>
    /// Decide on how to delaminate.
    /// </summary>
    private ProtoId<SupermatterDelaminationPrototype> GetPreferredDelamination(Entity<SupermatterComponent> ent, float power)
    {
        if (ent.Comp.ForcedDelamination is { } forcedDelam)
            return forcedDelam;

        foreach (var id in ent.Comp.EnabledDelaminations)
        {
            if (!PrototypeManager.Resolve(id, out var delam))
                continue;

            if (CheckDelaminationRequirements(delam.Requirements, ent.Comp.GasStorage, power))
                return delam;
        }

        return ent.Comp.DefaultDelamination;
    }

    private static bool CheckDelaminationRequirements(SupermatterDelaminationRequirements req, GasMixture gasStorage, float power)
    {
        if (req.MinPower is { } minPower && power < minPower)
            return false;

        if (req.MaxPower is { } maxPower && power > maxPower)
            return false;

        var absorbedMoles = gasStorage.TotalMoles;

        if (req.MinMoles is { } minMoles && absorbedMoles < minMoles)
            return false;

        if (req.MaxMoles is { } maxMoles && absorbedMoles > maxMoles)
            return false;

        if (req.GasRatio is { Count: > 0 })
        {
            foreach (var (gas, minRatio) in req.GasRatio)
            {
                if (GetGasRatio(gasStorage, absorbedMoles, gas) >= minRatio)
                    continue;

                return false;
            }
        }

        return true;
    }
}

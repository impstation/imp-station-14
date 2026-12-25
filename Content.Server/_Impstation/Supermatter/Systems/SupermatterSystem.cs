using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Text;
using Content.Server.Atmos.EntitySystems;
using Content.Server.Chat.Managers;
using Content.Server.Chat.Systems;
using Content.Server.GameTicking;
using Content.Server.Radio.EntitySystems;
using Content.Server.Singularity.Components;
using Content.Server.Singularity.EntitySystems;
using Content.Shared._Impstation.Supermatter;
using Content.Shared._Impstation.Supermatter.Components;
using Content.Shared._Impstation.Supermatter.Prototypes;
using Content.Shared._Impstation.Supermatter.Systems;
using Content.Shared.Atmos;
using Content.Shared.Chat;
using Content.Shared.Database;
using Content.Shared.Physics;
using Robust.Server.GameObjects;
using Robust.Shared.Audio;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Player;
using Robust.Shared.Random;

namespace Content.Server._Impstation.Supermatter.Systems;

public sealed partial class SupermatterSystem : SharedSupermatterSystem
{
    [Dependency] private readonly AtmosphereSystem _atmosphere = default!;
    [Dependency] private readonly ChatSystem _chat = default!;
    [Dependency] private readonly IChatManager _chatManager = default!;
    [Dependency] private readonly GameTicker _gameTicker = default!;
    [Dependency] private readonly GravityWellSystem _gravityWell = default!;
    [Dependency] private readonly RadioSystem _radio = default!;

    /// <summary>
    /// This is used for the gravitational disturbances produced by the supermatter.
    /// </summary>
    private EntityQuery<GravityWellComponent> _gravityWellQuery;

    /// <summary>
    /// This is used to update the supermatter's glow.
    /// </summary>
    private EntityQuery<PointLightComponent> _lightQuery;

    /// <inheritdoc />
    public override void Initialize()
    {
        base.Initialize();

        InitializeAtmosTick();
        InitializeCollision();

        _gravityWellQuery = GetEntityQuery<GravityWellComponent>();
        _lightQuery = GetEntityQuery<PointLightComponent>();

        SubscribeLocalEvent<SupermatterComponent, GravPulseEvent>(OnGravPulse);

        SubscribeLocalEvent<SupermatterComponent, SupermatterStatusChangedEvent>(OnSupermatterStatusChanged);
        SubscribeLocalEvent<SupermatterComponent, SupermatterDamagedEvent>(OnSupermatterDamaged);
        SubscribeLocalEvent<SupermatterComponent, SupermatterDelaminationStartedEvent>(OnSupermatterDelaminationStarted);
        SubscribeLocalEvent<SupermatterComponent, SupermatterDelaminationCancelledEvent>(OnSupermatterDelaminationCancelled);
        SubscribeLocalEvent<SupermatterComponent, SupermatterAnnouncementEvent>(OnSupermatterAnnouncement);
    }

    protected override void OnDelamination(Entity<SupermatterComponent> ent, SupermatterDelaminationPrototype delam)
    {
        _chatManager.SendAdminAlert($"{ToPrettyString(ent):uid} delaminated with type {ent.Comp.PreferredDelamination} at {Transform(ent).Coordinates:coordinates}");

        var xform = Transform(ent);
        var mapId = xform.MapID;
        var mapFilter = Filter.BroadcastMap(mapId);
        var message = Loc.GetString("supermatter-delam-player");
        var wrappedMessage = Loc.GetString("chat-manager-server-wrap-message", ("message", message));

        // see if this can be put in shared
        // Send the reality distortion message to every player on the map
        _chatManager.ChatMessageToManyFiltered(mapFilter,
            ChatChannel.Server,
            message,
            wrappedMessage,
            ent,
            false,
            true,
            Color.Red);

        // Play the reality distortion sound for every player on the map
        Audio.PlayGlobal(ent.Comp.DistortSound, mapFilter, true);

        // now we run the gamerules
        foreach (var gameRule in delam.GameRules)
        {
            // delamination game rules
            var gameRuleEnt = _gameTicker.AddGameRule(gameRule);
            _gameTicker.StartGameRule(gameRuleEnt);
        }
    }

    /// <summary>
    /// Decide on how to delaminate.
    /// </summary>
    private bool TryChooseDelaminationPrototype(Entity<SupermatterComponent> ent, [NotNullWhen(true)] out SupermatterDelaminationPrototype? proto)
    {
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

    /// <summary>
    /// Generate temporary anomalies depending on accumulated power.
    /// </summary>
    private void GenerateAnomalies(EntityUid uid, SupermatterComponent sm)
    {
        if (sm.Status == SupermatterStatusType.Inactive)
            return;

        var xform = Transform(uid);
        var anomalies = 0;

        if (!TryComp<MapGridComponent>(xform.GridUid, out var grid))
            return;

        // Note that this is run every atmos device update which is around 0.57 seconds
        // Random anomaly chances: ~1/6000 when active
        if (Random.Prob(1 / sm.AnomalyNaturalChance))
            anomalies++;
        // Random anomaly chances: ~1/150 if damage penalty
        if (sm.Damage > sm.DamagePenaltyPoint && Random.Prob(1 / sm.AnomalyDamagePenaltyChance))
            anomalies++;
        // Random anomaly chances: ~1/500 if power penalty
        if (sm.Power > SupermatterConstants.PowerPenaltyThreshold && Random.Prob(1 / sm.AnomalyPenaltyChance))
            anomalies++;
        // Random anomaly chances: ~1/150 if severe power penalty
        if (sm.Power > SupermatterConstants.SeverePowerPenaltyThreshold && Random.Prob(1 / sm.AnomalySeverePenaltyChance))
            anomalies++;

        if (anomalies == 0)
            return;

        var tiles = GetSpawningPoints(uid, sm, anomalies);
        if (tiles == null)
            return;

        foreach (var tileref in tiles)
            Spawn(sm.AnomalyPrototype, Map.ToCenterCoordinates(tileref, grid));
    }

    /// <summary>
    /// Gets random points around the supermatter.
    /// Most of this is from GetSpawningPoints() in SharedAnomalySystem
    /// </summary>
    private List<TileRef>? GetSpawningPoints(EntityUid uid, SupermatterComponent sm, int amount)
    {
        var xform = Transform(uid);

        if (!TryComp<MapGridComponent>(xform.GridUid, out var grid))
            return null;

        var localpos = xform.Coordinates.Position;
        var tilerefs = Map.GetLocalTilesIntersecting(
            xform.GridUid.Value,
            grid,
            new Box2(localpos + new Vector2(-sm.AnomalySpawnMaxRange, -sm.AnomalySpawnMaxRange), localpos + new Vector2(sm.AnomalySpawnMaxRange, sm.AnomalySpawnMaxRange)))
            .ToList();

        if (tilerefs.Count == 0)
            return null;

        var physQuery = GetEntityQuery<PhysicsComponent>();
        var resultList = new List<TileRef>();
        while (resultList.Count < amount)
        {
            if (tilerefs.Count == 0)
                break;

            var tileref = Random.Pick(tilerefs);
            var distance = MathF.Sqrt(MathF.Pow(tileref.X - xform.LocalPosition.X, 2) + MathF.Pow(tileref.Y - xform.LocalPosition.Y, 2));

            // Cut outer & inner circle
            if (distance > sm.AnomalySpawnMaxRange || distance < sm.AnomalySpawnMinRange)
            {
                tilerefs.Remove(tileref);
                continue;
            }

            var valid = true;

            foreach (var ent in Map.GetAnchoredEntities(xform.GridUid.Value, grid, tileref.GridIndices))
            {
                if (!physQuery.TryGetComponent(ent, out var body))
                    continue;

                if (body.BodyType != BodyType.Static ||
                    !body.Hard ||
                    (body.CollisionLayer & (int)CollisionGroup.Impassable) == 0)
                    continue;

                valid = false;
                break;
            }

            if (!valid)
            {
                tilerefs.Remove(tileref);
                continue;
            }

            resultList.Add(tileref);
        }

        return resultList;
    }

    private void LogFirstPower(EntityUid uid, SupermatterComponent sm, EntityUid target)
    {
        AdminLogger.Add(LogType.Unknown, LogImpact.Extreme, $"{ToPrettyString(uid):uid} was powered for the first time by {ToPrettyString(target):target} at {Transform(uid).Coordinates:coordinates}");
        _chatManager.SendAdminAlert($"{ToPrettyString(uid):uid} was powered for the first time by {ToPrettyString(target):target}");
        sm.HasBeenPowered = true;
    }

    private void LogFirstPower(EntityUid uid, SupermatterComponent sm, GasMixture gas)
    {
        AdminLogger.Add(LogType.Unknown, LogImpact.Extreme, $"{ToPrettyString(uid):uid} was powered for the first time by gas mixture at {Transform(uid).Coordinates:coordinates}");
        _chatManager.SendAdminAlert($"{ToPrettyString(uid):uid} was powered for the first time by gas mixture");
        sm.HasBeenPowered = true;
    }

    private void OnGravPulse(Entity<SupermatterComponent> ent, ref GravPulseEvent args)
    {
        if (!_gravityWellQuery.TryComp(ent, out var gravityWell))
            return;

        var randomPulse = 0.5f * Random.NextFloat(1f, 30f);
        var nextPulse = randomPulse;

        // Weights nextPulse to be closer to 0.5 depending on amount of moles, otherwise randomPulse
        if (ent.Comp.GasStorage is { })
            nextPulse = Math.Clamp(randomPulse / (ent.Comp.GasStorage.TotalMoles / 150f), 0.5f, randomPulse);

        _gravityWell.SetPulsePeriod(ent, TimeSpan.FromSeconds(nextPulse), gravityWell);

        var audioParams = AudioParams.Default.WithMaxDistance(gravityWell.MaxRange);
        Audio.PlayPvs(ent.Comp.PullSound, ent, audioParams);
    }

    private void OnSupermatterAnnouncement(Entity<SupermatterComponent> ent, ref SupermatterAnnouncementEvent args)
    {
        if (ent.Comp.SuppressAnnouncements)
            return;

        // We do not need to send any announcements if the supermatter is not damaged.
        if (MathHelper.CloseTo(ent.Comp.Damage, 0.0f, 0.05f))
            return;

        var integrity = GetIntegrity(ent.AsNullable()).ToString("0.00");
        var isHealing = ent.Comp.Damage < ent.Comp.DamageArchived;
        var isTakingDamage = ent.Comp.Damage > ent.Comp.DamageArchived;

        switch (ent.Comp.Status)
        {
            case SupermatterStatusType.Delaminating when ent.Comp.IsDelaminationAnnounced && ent.Comp.DelaminationTime.HasValue:
                {
                    var seconds = Math.Ceiling(ent.Comp.DelaminationTime.Value.TotalSeconds - Timing.CurTime.TotalSeconds);

                    var message = seconds switch
                    {
                        > 60 => Loc.GetString("supermatter-time-before-delam", ("time", ent.Comp.DelaminationTime.Value)),
                        < 5 => Loc.GetString("supermatter-seconds-before-delam-imminent", ("seconds", seconds)),
                        _ => Loc.GetString("supermatter-seconds-before-delam-countdown", ("seconds", seconds)),
                    };

                    if (seconds < 5 && SpeechQuery.TryComp(ent, out var speech))
                        speech.SoundCooldownTime = 4.5f;

                    SendSupermatterAnnouncement(ent, message, true);
                    break;
                }

            case >= SupermatterStatusType.Warning when isHealing:
                {
                    var message = Loc.GetString("supermatter-healing", ("integrity", integrity));
                    var global = ent.Comp.Status >= SupermatterStatusType.Emergency;

                    if (SpeechQuery.TryComp(ent, out var speech))
                        // Reset speech cooldown after healing is started
                        speech.SoundCooldownTime = 0.5f;

                    SendSupermatterAnnouncement(ent, message, global);
                    break;
                }

            case >= SupermatterStatusType.Warning when isTakingDamage && !ent.Comp.IsDelaminating:
                {
                    // We don't want to send the 0% integrity message, and we only want to emit the warning if the supermatter is taking damage. 
                    var isEmergency = ent.Comp.Damage >= ent.Comp.DamageEmergencyThreshold;
                    var message = Loc.GetString(isEmergency ? "supermatter-emergency" : "supermatter-warning",
                        ("integrity", integrity),
                        ("typeUpper", ent.Comp.IsShard ? "SHARD" : "CRYSTAL"),
                        ("type", ent.Comp.IsShard ? "shard" : "crystal"));
                    SendSupermatterAnnouncement(ent, message, isEmergency);

                    if (ent.Comp.Power >= SupermatterConstants.PowerPenaltyThreshold)
                    {
                        SendSupermatterAnnouncement(ent, Loc.GetString(ent.Comp.PowerlossInhibitor >= 0.5 ? "supermatter-threshold-power" : "supermatter-threshold-powerloss"));
                    }

                    if (ent.Comp.GasStorage != null && ent.Comp.GasStorage.TotalMoles >= SupermatterConstants.MolePenaltyThreshold)
                    {
                        message = Loc.GetString("supermatter-threshold-mole");
                        SendSupermatterAnnouncement(ent, message);
                    }

                    break;
                }
        }
    }

    // IMP TODO: will get changed to use staged threshold sys in future
    private void OnSupermatterDamaged(Entity<SupermatterComponent> ent, ref SupermatterDamagedEvent args)
    {
        UpdateAppearanceFromState(ent);

        if (ent.Comp.Damage >= ent.Comp.DamageDelaminationThreshold && !ent.Comp.IsDelaminating)
        {
            // Start the delamination process
            ent.Comp.IsDelaminating = true;
            ent.Comp.DelaminationTime = Timing.CurTime + ent.Comp.DelaminationDelay;

            var ev = new SupermatterDelaminationStartedEvent();
            RaiseLocalEvent(ent, ref ev);
        }
        else if (ent.Comp.Damage < ent.Comp.DamageDelaminationThreshold && ent.Comp.IsDelaminating)
        {
            // Cancel the delamination process
            ent.Comp.IsDelaminating = false;
            ent.Comp.DelaminationTime = null;

            var ev = new SupermatterDelaminationCancelledEvent();
            RaiseLocalEvent(ent, ref ev);
        }
    }

    private void OnSupermatterDelaminationCancelled(Entity<SupermatterComponent> ent, ref SupermatterDelaminationCancelledEvent args)
    {
        AdminLogger.Add(LogType.Unknown, LogImpact.Medium, $"{ToPrettyString(ent):uid} delamination cancelled");

        ent.Comp.IsDelaminationAnnounced = false;

        var integrity = GetIntegrity(ent.AsNullable()).ToString("0.00");
        SendSupermatterAnnouncement(ent, Loc.GetString("supermatter-delam-cancel", ("integrity", integrity)), true);
    }

    private void OnSupermatterDelaminationStarted(Entity<SupermatterComponent> ent, ref SupermatterDelaminationStartedEvent args)
    {
        if (!PrototypeManager.Resolve(ent.Comp.PreferredDelamination, out var delam))
            return;

        AdminLogger.Add(LogType.Unknown, LogImpact.Medium, $"{ToPrettyString(ent):uid} delamination started with type {ent.Comp.PreferredDelamination}");
        _chatManager.SendAdminAlert($"{ToPrettyString(ent):uid} delamination started with type {ent.Comp.PreferredDelamination}");

        var sb = new StringBuilder();
        sb.AppendLine(Loc.GetString(delam.Message ?? "supermatter-delam-generic",
            ("typeUpper", ent.Comp.IsShard ? "SHARD" : "CRYSTAL"),
            ("type", ent.Comp.IsShard ? "shard" : "crystal")));
        sb.Append(Loc.GetString("supermatter-time-before-delam", ("time", ent.Comp.DelaminationDelay.TotalSeconds)));

        ent.Comp.IsDelaminationAnnounced = true;
        SendSupermatterAnnouncement(ent, sb.ToString(), true);

        SetNextAnnouncementTime(ent.AsNullable());
    }

    // IMP TODO: will get changed to use staged threshold sys in future
    private void OnSupermatterStatusChanged(Entity<SupermatterComponent> ent, ref SupermatterStatusChangedEvent args)
    {
        UpdateAppearanceFromState(ent);
        UpdateLinkedPorts(ent);

        // We should have the supermatter announce itself after its status changes
        // Only do this for less than delaminating status so we don't clobber the ominous countdown.
        if (ent.Comp.Status < SupermatterStatusType.Delaminating)
            SetNextAnnouncementTime(ent.AsNullable(), TimeSpan.FromSeconds(1));
    }

    /// <summary>
    /// Sends the given message to local chat and a radio channel
    /// </summary>
    /// <param name="global">If true, sends the message to the common radio</param>
    private void SendSupermatterAnnouncement(Entity<SupermatterComponent> ent, string message, bool global = false)
    {
        if (ent.Comp.SuppressAnnouncements)
            return;

        if (string.IsNullOrEmpty(message))
            return;

        UpdateSpeech(ent);

        var channel = global ? ent.Comp.ChannelGlobal : ent.Comp.Channel;

        _chat.TrySendInGameICMessage(ent, message, InGameICChatType.Speak, hideChat: false, checkRadioPrefix: true);
        _radio.SendRadioMessage(ent, message, channel, ent);
    }

    private void SetNextAnnouncementTime(Entity<SupermatterComponent?> ent, TimeSpan delay)
    {
        if (!SupermatterQuery.Resolve(ent, ref ent.Comp))
            return;

        ent.Comp.AnnounceNext = Timing.CurTime + delay;
    }

    // IMP TODO: will get changed to use staged threshold sys in future
    /// <summary>
    /// Checks the supermatter's status and updates it accordingly, then raises a status changed event if it has changed.
    /// </summary>
    private void UpdateSupermatterStatus(Entity<SupermatterComponent> ent)
    {
        var currentStatus = CalculateSupermatterStatus(ent.AsNullable());

        if (ent.Comp.Status == currentStatus)
            return;

        ent.Comp.Status = currentStatus;
        // IMP TODO: will get changed to use staged threshold sys in future
        var ev = new SupermatterStatusChangedEvent();
        RaiseLocalEvent(ent, ref ev);
    }

    /// <summary>
    /// Plays normal/delam sounds at a rate determined by power and damage
    /// </summary>
    private void UpdateAccent(Entity<SupermatterComponent> ent)
    {
        if (ent.Comp.AccentLastTime >= Timing.CurTime || !Random.Prob(0.05f))
            return;

        var aggression = Math.Min((ent.Comp.Damage / 800) * (ent.Comp.Power / 2500), 1) * 100;
        var nextSound = Math.Max(Math.Round((100 - aggression) * 5), ent.Comp.AccentMinCooldown.TotalSeconds);

        var sound = ent.Comp.CalmAccent;

        if (ent.Comp.AccentLastTime + TimeSpan.FromSeconds(nextSound) > Timing.CurTime)
            return;

        if (ent.Comp.Status >= SupermatterStatusType.Danger)
            sound = ent.Comp.DelamAccent;

        ent.Comp.AccentLastTime = Timing.CurTime;
        Audio.PlayPvs(sound, Transform(ent).Coordinates);
    }

    /// <summary>
    /// Trigger the linked port for the current status.
    /// </summary>
    /// <param name="ent"></param>
    private void UpdateLinkedPorts(Entity<SupermatterComponent> ent)
    {
        if (!LinkQuery.HasComp(ent))
            return;

        if (!ent.Comp.SignalPorts.TryGetValue(ent.Comp.Status, out var port))
            return;

        Link.InvokePort(ent, port);
    }
}

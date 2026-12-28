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
using Content.Shared.Chat;
using Robust.Shared.Audio;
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
    [Dependency] private readonly IRobustRandom _random = default!;
    private EntityQuery<GravityWellComponent> _gravityWellQuery;

    /// <inheritdoc />
    public override void Initialize()
    {
        base.Initialize();

        InitializeAtmosTick();

        _gravityWellQuery = GetEntityQuery<GravityWellComponent>();

        SubscribeLocalEvent<SupermatterComponent, GravPulseEvent>(OnGravPulse);
    }

    private void OnGravPulse(Entity<SupermatterComponent> ent, ref GravPulseEvent args)
    {
        if (!_gravityWellQuery.TryComp(ent, out var gravityWell))
            return;

        var randomPulse = 0.5f * _random.NextFloat(1f, 30f);
        var nextPulse = randomPulse;

        // Weights nextPulse to be closer to 0.5 depending on amount of moles, otherwise randomPulse
        if (ent.Comp.GasStorage is { })
            nextPulse = Math.Clamp(randomPulse / (ent.Comp.GasStorage.TotalMoles / 150f), 0.5f, randomPulse);

        _gravityWell.SetPulsePeriod(ent, TimeSpan.FromSeconds(nextPulse), gravityWell);

        var audioParams = AudioParams.Default.WithMaxDistance(gravityWell.MaxRange);
        Audio.PlayPvs(ent.Comp.PullSound, ent, audioParams);
    }

    // this one probably could be easily made into a threshold sys
    /// <summary>
    /// Plays normal/delam sounds at a rate determined by power and damage
    /// </summary>
    private void UpdateAccent(Entity<SupermatterComponent> ent)
    {
        if (ent.Comp.AccentLastTime >= Timing.CurTime || !_random.Prob(0.05f))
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
    /// Sends the given message to local chat and a radio channel
    /// </summary>
    /// <param name="global">If true, sends the message to the common radio</param>
    protected override void SendSupermatterAnnouncement(Entity<SupermatterComponent> ent, string message, bool global = false)
    {
        if (ent.Comp.SuppressAnnouncements)
            return;

        if (string.IsNullOrEmpty(message))
            return;

        var channel = global ? SharedChatSystem.CommonChannel : ent.Comp.Channel;

        _chat.TrySendInGameICMessage(ent, message, InGameICChatType.Speak, hideChat: false, checkRadioPrefix: true);
        _radio.SendRadioMessage(ent, message, channel, ent);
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
            _gameTicker.StartGameRule(gameRule);
        }
    }
}

using Content.Server.GameTicking.Rules;
using Content.Shared.QB.Slasher.Components;
using Content.Shared.Flash;
using Content.Shared.Flash.Components;
using Content.Shared.GameTicking.Components;
using Content.Shared.Humanoid;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Content.Shared.Revenant.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Player;
using Content.Shared.Mind;

namespace Content.Server.QB.Slasher.Events;

/// <summary>
/// Flashes living crew on the pulse station and plays haunting ambience.
/// </summary>
public sealed class SlasherGameRuleRevenantSpookSystem : SlasherPulseGameRuleSystem<SlasherGameRuleRevenantSpookComponent>
{
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedFlashSystem _flash = default!;
    [Dependency] private readonly MobStateSystem _mobState = default!;
    [Dependency] private readonly SharedMindSystem _mind = default!;

    /// <summary>
    /// Finds eligible witnesses on the pulse station and applies the configured haunt effects.
    /// </summary>
    /// <param name="uid">Rule entity UID.</param>
    /// <param name="component">Rule configuration component.</param>
    /// <param name="gameRule">Base game-rule component.</param>
    /// <param name="args">Rule start event data.</param>
    protected override void Started(EntityUid uid, SlasherGameRuleRevenantSpookComponent component, GameRuleComponent gameRule, GameRuleStartedEvent args)
    {
        base.Started(uid, component, gameRule, args);

        if (!TryGetPulseStation(out var chosenStation))
            return;

        var witnesses = new List<EntityUid>();
        foreach (var mind in _mind.GetAliveHumans())
        {
            if (mind.Comp.OwnedEntity is not { } mobUid)
                continue;

            if (!IsOnPulseStation(mobUid, chosenStation))
                continue;

            if (HasComp<RevenantComponent>(mobUid)
                || HasComp<SlasherRoleComponent>(mobUid)
                || HasComp<SlasherEffigyComponent>(mobUid)
                || !_mobState.IsAlive(mobUid))
                continue;

            witnesses.Add(mobUid);
        }

        if (witnesses.Count == 0)
            return;

        foreach (var witness in witnesses)
        {
            _flash.Flash(witness, null, null, component.FlashDuration, slowTo: 0.8f, displayPopup: false);
        }

        _audio.PlayGlobal(component.HauntSound, Filter.Broadcast(), true);
    }
}

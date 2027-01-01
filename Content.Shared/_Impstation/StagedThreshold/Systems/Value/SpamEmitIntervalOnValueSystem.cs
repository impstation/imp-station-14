using Content.Shared._Impstation.StagedThreshold.Components.Value;
using Content.Shared.Sound.Components;
using Robust.Shared.Timing;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class SpamEmitIntervalOnValueSystem : BaseXOnValueSystem<SpamEmitIntervalOnValueComponent>
{
    [Dependency] private readonly IGameTiming _timing = default!;

    protected override void OnValueChanged(Entity<SpamEmitIntervalOnValueComponent> ent, ref StagedThresholdValueChangedEvent args)
    {
        if (!TryComp<SpamEmitSoundComponent>(ent, out var spamEmit))
            return;

        var valueBlend = args.NewValue / ent.Comp.MaxValue;
        var ev = new BeforeSpamEmitIntervalOnValueEvent(valueBlend, args.Key);
        RaiseLocalEvent(ent, ref ev);

        var blend = Math.Clamp(ev.Blend, 0f, 1f);
        spamEmit.MinInterval = MathHelper.Lerp(ent.Comp.StartMinInterval, ent.Comp.EndMinInterval, blend);
        spamEmit.MaxInterval = MathHelper.Lerp(ent.Comp.StartMaxInterval, ent.Comp.EndMaxInterval, blend);

        var maxNextSound = _timing.CurTime + spamEmit.MaxInterval;
        if (spamEmit.NextSound <= maxNextSound)
            return;

        spamEmit.NextSound = maxNextSound;
        Dirty(ent, spamEmit);
    }
}

[ByRefEvent]
public record struct BeforeSpamEmitIntervalOnValueEvent(float Blend, string Key);

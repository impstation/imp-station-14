using Content.Shared._Impstation.StagedThreshold.Components.Value;
using Content.Shared.Sound.Components;
using Robust.Shared.Timing;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Value;

public sealed partial class SpamEmitIntervalOnValueSystem : BaseXOnValueSystem<SpamEmitIntervalOnValueComponent>
{
    [Dependency] private readonly IGameTiming _timing = default!;

    protected override void OnValueChanged(Entity<SpamEmitIntervalOnValueComponent> ent, ref CurrentValueChangedEvent args)
    {
        if (!TryComp<SpamEmitSoundComponent>(ent, out var spamEmit))
            return;

        var valueScalar = args.NewValue / ent.Comp.Divisor;
        var ev = new BeforeSpamEmitIntervalOnValueEvent(valueScalar, args.Key);
        RaiseLocalEvent(ent, ref ev);

        var clampedScalar = Math.Clamp(ev.Scalar, 0f, 1f);
        var scalar = MathHelper.Lerp(ent.Comp.MaxScalar, ent.Comp.MinScalar, clampedScalar);

        spamEmit.MinInterval = ent.Comp.BaseMin * scalar;
        spamEmit.MaxInterval = ent.Comp.BaseMax * scalar;

        var maxNextSound = _timing.CurTime + spamEmit.MaxInterval;
        if (spamEmit.NextSound <= maxNextSound)
            return;

        spamEmit.NextSound = maxNextSound;
        Dirty(ent, spamEmit);
    }
}

[ByRefEvent]
public record struct BeforeSpamEmitIntervalOnValueEvent(float Scalar, string Key);

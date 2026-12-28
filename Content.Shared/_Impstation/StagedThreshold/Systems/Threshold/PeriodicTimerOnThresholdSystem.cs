using Content.Shared._Impstation.StagedThreshold.Components.Threshold;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared._Impstation.StagedThreshold.Systems.Threshold;

public sealed partial class PeriodicTimerOnThresholdSystem : BaseXOnThresholdSystem<PeriodicTimerOnThresholdComponent>
{
    [Dependency] private readonly IGameTiming _timing = default!;

    protected override void OnThresholdChanged(Entity<PeriodicTimerOnThresholdComponent> ent, ref StagedThresholdChangedEvent args)
    {
        ent.Comp.NextPeriodic = ent.Comp.PeriodicAfterThreshold + _timing.CurTime;
        Dirty(ent);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<PeriodicTimerOnThresholdComponent, StagedThresholdComponent>();
        while (query.MoveNext(out var uid, out var periodic, out var stagedThreshold))
        {
            if (periodic.NextPeriodic >= _timing.CurTime)
                continue;


            var ev = new PeriodicStagedThresholdEvent(stagedThreshold.CurrentStagedThresholds, periodic.PeriodicInterval);
            RaiseLocalEvent(uid, ref ev);

            periodic.NextPeriodic = ev.PeriodicInterval + _timing.CurTime;
            Dirty(uid, periodic);
        }
    }
}

[ByRefEvent]
public record struct PeriodicStagedThresholdEvent(Dictionary<string, ProtoId<StagedThresholdPrototype>> CurrentThresholds, TimeSpan PeriodicInterval);

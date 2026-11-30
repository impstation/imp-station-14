using Content.Shared.Atmos.Components;
using Content.Server.Atmos.EntitySystems;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Server.Traits.Assorted;

/// <summary>
/// What it says on the tin. Gives an entity a chance to spontaneously combust.
/// The entity in question MUST be flammable or this will do nothing.
/// </summary
public sealed class SpontaneousCombustionSystem : EntitySystem
{
    private TimeSpan _timer = TimeSpan.Zero;

    [Dependency] private readonly IGameTiming _gameTiming = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly FlammableSystem _flammable = default!;

    public override void Initialize()
    {
        base.Initialize();
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_gameTiming.CurTime < _timer || !_gameTiming.IsFirstTimePredicted)
            return;

        _timer = _gameTiming.CurTime + TimeSpan.FromSeconds(2);

        var query = EntityQueryEnumerator<SpontaneousCombustionComponent>();
        while (query.MoveNext(out var uid, out var exploder))
        {
            /// Combustion chance is set to 0.001% every 2 seconds. tried 0.01% in testing but it went FAST
            if (_random.Prob(exploder.CombustionChance) && TryComp<FlammableComponent>(uid, out var flammable))
            {
                _flammable.SetFireStacks(uid, flammable.MaximumFireStacks, flammable, true);
            }
        }
    }
}

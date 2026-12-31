using Content.Server._Impstation.StrangeMoods;
using Content.Shared._Impstation.EntityEffects.Effects;
using Content.Shared._Impstation.StrangeMoods;
using Content.Shared.EntityEffects;

namespace Content.Server._Impstation.EntityEffects.Effects;

public sealed class StrangeMoodsRefreshEffectSystem : EntityEffectSystem<StrangeMoodsComponent, StrangeMoodsRefresh>
{
    [Dependency] private readonly StrangeMoodsSystem _moods = default!;

    protected override void Effect(Entity<StrangeMoodsComponent> ent, ref EntityEffectEvent<StrangeMoodsRefresh> args)
    {
        _moods.RefreshMoods(ent);
    }
}

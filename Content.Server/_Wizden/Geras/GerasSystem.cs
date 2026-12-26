using Content.Server.Polymorph.Systems;
using Content.Server.Popups;
using Content.Shared.Humanoid;
using Content.Shared.Polymorph;
using Content.Shared.Sprite;
using Content.Shared._Wizden.Geras;
using Robust.Shared.Player;

namespace Content.Server.Geras;

/// <inheritdoc/>
public sealed class GerasSystem : SharedGerasSystem
{
    [Dependency] private readonly SharedAppearanceSystem _appearance = default!;
    [Dependency] private readonly PolymorphSystem _polymorphSystem = default!;
    [Dependency] private readonly PopupSystem _popupSystem = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<GerasComponent, PolymorphActionEvent>(OnPolymorphAction);
    }

    private void OnPolymorphAction(EntityUid uid, GerasComponent component, PolymorphActionEvent args)
    {
        var colors = GrabHumanoidColors(uid); // begin imp

        var ent = _polymorphSystem.PolymorphEntity(uid, component.GerasPolymorphId);

        if (colors != null) // match the colors of the slime geras to the skin color of the slime
        {
            (var skinColor, var eyeColor) = colors.Value;
            if (TryComp<RandomSpriteComponent>(ent, out var randomSprite)) // we have to do this using RandomSpriteComponent, otherwise I'd be making a whole species prototype just for this.
            {
                foreach (var entry in randomSprite.Selected)
                {
                    var state = randomSprite.Selected[entry.Key];
                    state.Color = entry.Key switch
                    {
                        "colorMap" => skinColor,
                        "eyesMap" => eyeColor,
                        _ => state.Color
                    };
                    randomSprite.Selected[entry.Key] = state;
                }
                Dirty(ent.Value, randomSprite);
            }
        } // end imp

        if (!ent.HasValue)
            return;

        _popupSystem.PopupEntity(Loc.GetString("geras-popup-morph-message-others", ("entity", ent.Value)), ent.Value, Filter.PvsExcept(ent.Value), true);
        _popupSystem.PopupEntity(Loc.GetString("geras-popup-morph-message-user"), ent.Value, ent.Value);

        args.Handled = true;
    }

    private (Color, Color)? GrabHumanoidColors(EntityUid entity) // imp
    {
        if (TryComp<HumanoidAppearanceComponent>(entity, out var humanoid)) //Get Humanoid Appearance
        {
            var skinColor = humanoid.SkinColor;
            var eyeColor = humanoid.EyeColor;
            return (skinColor, eyeColor);
        }
        return null; // if (for some reason - like perhaps admin intervention) a non-humanoid or someone with no bloodstream ascends, we don't want to try to modify the colors.
    }
}

using Content.Shared.Humanoid;
using Content.Shared.Polymorph;

namespace Content.Shared._Wizden.Geras;

/// <summary>
/// Geras is the god of old age, and A geras is the small morph of a slime. This system handles misc. things related to the Geras polymorph.
/// </summary>
public abstract class GerasSystem : EntitySystem
{
    [Dependency] private readonly SharedAppearanceSystem _appearance = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        SubscribeLocalEvent<GerasComponent, PolymorphActionEvent>(OnPolymorphAction);
    }

    private void OnPolymorphAction(EntityUid uid, GerasComponent component, PolymorphActionEvent args)
    {
        var skinColor = Color.Green;

        if (TryComp<HumanoidAppearanceComponent>(uid, out var humanComp))
        {
            skinColor = humanComp.SkinColor;
        }

        if (TryComp<AppearanceComponent>(uid, out var appearanceComp))
        {
            _appearance.SetData(uid, GeraColor.Color, skinColor, appearanceComp);
        }

        args.Handled = true;
    }
}


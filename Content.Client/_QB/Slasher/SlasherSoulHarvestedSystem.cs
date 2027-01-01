using Content.Shared.QB.Slasher.Components;
using Content.Shared.StatusIcon.Components;
using Robust.Shared.Prototypes;

namespace Content.Client.QB.Slasher;

/// <summary>
/// Adds the soul-harvested status icon to victims that currently have a harvest lockout marker.
/// </summary>
public sealed class SlasherSoulHarvestedSystem : EntitySystem
{
    [Dependency] private readonly IPrototypeManager _prototype = default!;

    /// <summary>Registers the icon provider for victims with an active harvest lockout.</summary>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SlasherSoulHarvestedComponent, GetStatusIconsEvent>(OnGetStatusIcon);
    }

    /// <summary>Adds the harvest lockout icon to the victim's available status icons.</summary>
    private void OnGetStatusIcon(Entity<SlasherSoulHarvestedComponent> ent, ref GetStatusIconsEvent args)
    {
        if (_prototype.TryIndex(ent.Comp.StatusIcon, out var iconPrototype))
            args.StatusIcons.Add(iconPrototype);
    }
}
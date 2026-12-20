namespace Content.Shared._Wizden.Geras;

/// <summary>
/// Geras is the god of old age, and A geras is the small morph of a slime. This system handles misc. things related to the Geras polymorph.
/// </summary>
public abstract partial class SharedGerasSystem : EntitySystem
{
    /// <inheritdoc/>
    public override void Initialize()
    {
        SubscribeLocalEvent<GerasComponent, MapInitEvent>(OnMapInit);
    }

    private void OnMapInit(EntityUid uid, GerasComponent component, MapInitEvent args)
    {
        // alert
    }
}


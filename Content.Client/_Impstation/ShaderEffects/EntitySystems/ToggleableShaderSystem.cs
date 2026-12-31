using Content.Shared._Impstation.CCVar;
using Content.Shared._Impstation.ShaderEffects.Components;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Shared.Configuration;
using Robust.Shared.Prototypes;

namespace Content.Client._Impstation.ShaderEffects.EntitySystems;

public sealed partial class ToggleableShaderSystem : EntitySystem
{
    [Dependency] private readonly IConfigurationManager _config = default!;
    [Dependency] private readonly SpriteSystem _sprite = default!;
    [Dependency] private readonly IPrototypeManager _proto = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ToggleableShaderComponent, ComponentInit>(OnComponentInit);

        // This sucks and I hate it but there's seemingly no way to just listen for when any CVar changes that i can find
        // When that eventually gets added HOPEFULLY, then these will be able to be merged into one.
        // Until that day, if you want to add a new toggleable shader effect, you have to add one of these.
        Subs.CVar(_config, ImpCCVars.DisablePlasmaShader, OnCvarChange,true);
        Subs.CVar(_config, ImpCCVars.DisableUraniumShader, OnCvarChange,true);
    }

    /// <summary>
    ///     Called when a relevant CVar is changed so we can update the value.
    /// </summary>
    private void OnCvarChange(bool value)
    {
        var shaderQuery = EntityQueryEnumerator<ToggleableShaderComponent>();
        while (shaderQuery.MoveNext(out var uid, out var comp))
        {
            TryToggleShader((uid, comp));
        }
    }

    /// <summary>
    ///     Called when a Component starts up.
    /// </summary>
    /// <param name="entity">The Entity.</param>
    /// <param name="args">Our Event.</param>
    private void OnComponentInit(Entity<ToggleableShaderComponent> entity, ref ComponentInit args)
    {
        TryToggleShader(entity);
    }

    /// <summary>
    ///     Makes a new instance of the shader and sets its enabled status.
    /// </summary>
    /// <param name="entity">The entity whose shader we're changing.</param>
    private void TryToggleShader(Entity<ToggleableShaderComponent> entity)
    {
        if (!TryComp<SpriteComponent>(entity, out var comp))
            return;

        if (!_sprite.TryGetLayer((entity.Owner, comp), entity.Comp.TargetLayer, out var layer, false) ||
            layer == null)
            return;

        var toggle = _config.GetCVar(entity.Comp.CVar).ToString() == "True";
        var shaderCopy = _proto.Index<ShaderPrototype>(entity.Comp.Shader).InstanceUnique();
        shaderCopy.SetParameter("enabled", !toggle);

        layer.Shader = shaderCopy;
        comp.RaiseShaderEvent = true;
    }
}

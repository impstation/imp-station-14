using Content.Shared._Impstation.CCVar;
using Content.Shared._Impstation.ShaderEffects.Components;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Shared.Configuration;
using Robust.Shared.Prototypes;

namespace Content.Client._Impstation.ShaderEffects.EntitySystems;

public sealed partial class PostShaderToggleSystem : EntitySystem
{
    [Dependency] private readonly IConfigurationManager _config = default!;
    [Dependency] private readonly SpriteSystem _sprite = default!;
    [Dependency] private readonly IPrototypeManager _proto = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<PostShaderToggleComponent, ComponentInit>(OnComponentInit);
        SubscribeLocalEvent<PostShaderToggleComponent, BeforePostShaderRenderEvent>(OnShaderRender);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="entity">The Entity.</param>
    /// <param name="args">Our Event.</param>
    private void OnComponentInit(Entity<PostShaderToggleComponent> entity, ref ComponentInit args)
    {
        TryToggleShader(entity);
    }

    /// <summary>
    ///     Loop through the entities to update their shaders.
    /// </summary>
    /// <remarks>I feel dirty doing this but until CVars trigger events I'm not sure of another way around it.</remarks>
    public override void Update(float frameTime)
    {
        var shaderQuery = EntityQueryEnumerator<PostShaderToggleComponent>();
        while (shaderQuery.MoveNext(out var uid, out var comp))
        {
            TryToggleShader((uid, comp));
        }
    }

    /// <summary>
    ///     Makes a new instance of the shader and sets its enabled status.
    /// </summary>
    /// <param name="entity">The entity whose shader we're changing.</param>
    private void TryToggleShader(Entity<PostShaderToggleComponent> entity)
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
        //comp.PostShader = shaderCopy;
        comp.RaiseShaderEvent = true;
    }
}

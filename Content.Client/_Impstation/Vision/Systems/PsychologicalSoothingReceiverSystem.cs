using Content.Shared._Impstation.Vision.Components;
using Robust.Client.GameObjects;

namespace Content.Client._Impstation.Vision.Systems;

public sealed class PsychologicalSoothingReceiverSystem : EntitySystem
{
    [Dependency] private readonly SpriteSystem _sprite = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<PsychologicalSoothingReceiverComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<PsychologicalSoothingReceiverComponent, AfterAutoHandleStateEvent>(OnHandleState);
        SubscribeLocalEvent<PsychologicalSoothingReceiverComponent, ComponentShutdown>(OnShutdown);
    }

    private void OnStartup(Entity<PsychologicalSoothingReceiverComponent> ent, ref ComponentStartup args)
    {
        UpdateTransparency(ent, ent.Comp.SoothedCurrent);
    }

    private void OnHandleState(Entity<PsychologicalSoothingReceiverComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        UpdateTransparency(ent, ent.Comp.SoothedCurrent);
    }

    private void OnShutdown(Entity<PsychologicalSoothingReceiverComponent> ent, ref ComponentShutdown args)
    {
        UpdateTransparency(ent, 0f);
    }

    private void UpdateTransparency(EntityUid uid, float transparency)
    {
        if (!_sprite.TryGetLayer(uid, PsychologicalSoothingReceiverVisualLayers.Base, out var layer, false))
            return;

        _sprite.LayerSetColor(layer, layer.Color.WithAlpha(transparency));
    }
}

public enum PsychologicalSoothingReceiverVisualLayers : byte
{
    Base,
}

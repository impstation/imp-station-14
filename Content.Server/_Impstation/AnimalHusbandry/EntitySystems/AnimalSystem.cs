using Content.Shared._Impstation.AnimalHusbandry.Components;
using Content.Shared._Impstation.AnimalHusbandry.EntitySystems;
using Content.Shared._Impstation.AnimalHusbandry.Events.AnimalAnalyzer;

namespace Content.Server._Impstation.AnimalHusbandry.EntitySystems;

/// <summary>
///     System that handles general animal welfare
/// </summary>
public sealed partial class AnimalSystem : SharedAnimalSystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<AnimalComponent, AnimalAnalyzerAttemptEvent>(OnAnimalAnalyzerAttempt);
    }

    private void OnAnimalAnalyzerAttempt(Entity<AnimalComponent> entity, ref AnimalAnalyzerAttemptEvent args)
    {
        if (args.Handled)
            return;

        args.Target = entity;
        args.TargetProto = MetaData(entity.Owner).EntityPrototype?.ID;

        args.Handled = true;
    }
}

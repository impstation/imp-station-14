using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.AnimalHusbandry.MoodReacts.Components;

[Serializable, ImplicitDataDefinitionForInheritors]
public abstract partial class BaseMoodReactComponent : Component
{
    /// <summary>
    ///     The modifier this component will try to add to the entity's mood.
    /// </summary>
    [ViewVariables, DataField(required: true)]
    public EntProtoId? MoodModifier;
}

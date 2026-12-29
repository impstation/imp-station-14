using Content.Shared.Random;
using Robust.Shared.Prototypes;

namespace Content.Server._Impstation.Borgs.LawSync;

[RegisterComponent]
public sealed partial class RandomLawboardComponent : Component
{
    [DataField(required: true)]
    public ProtoId<WeightedRandomPrototype> lawboards = string.Empty;
}
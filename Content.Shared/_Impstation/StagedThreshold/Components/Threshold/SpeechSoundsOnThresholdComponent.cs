using Content.Shared.Speech;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold.Components.Threshold;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SpeechSoundsOnThresholdComponent : BaseXOnStagedThresholdComponent
{
    [DataField, AutoNetworkedField]
    public Dictionary<ProtoId<StagedThresholdPrototype>, ProtoId<SpeechSoundsPrototype>> Sounds = new();
}

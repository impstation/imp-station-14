using Content.Shared.Speech;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold.Components.Threshold;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SpeechSoundOnThresholdComponent : BaseXOnStagedThresholdComponent
{
    [DataField, AutoNetworkedField]
    public Dictionary<ProtoId<StagedThresholdPrototype>, ProtoId<SpeechSoundsPrototype>?> Sounds = new();

    [DataField, AutoNetworkedField]
    public Dictionary<ProtoId<StagedThresholdPrototype>, AudioParams> AudioParams = new();

    [DataField, AutoNetworkedField]
    public Dictionary<ProtoId<StagedThresholdPrototype>, float> Cooldowns = new();
}

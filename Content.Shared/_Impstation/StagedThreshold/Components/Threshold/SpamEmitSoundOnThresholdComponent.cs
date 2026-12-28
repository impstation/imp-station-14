using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.StagedThreshold.Components.Threshold;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SpamEmitSoundOnThresholdComponent : BaseXOnStagedThresholdComponent
{
    [DataField, AutoNetworkedField]
    public Dictionary<ProtoId<StagedThresholdPrototype>, SoundSpecifier> Sounds = new();
}

using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared._Impstation.StagedThreshold.Components.Threshold;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState, AutoGenerateComponentPause]
public sealed partial class PeriodicTimerOnThresholdComponent : BaseXOnStagedThresholdComponent
{
    [DataField, AutoNetworkedField]
    public TimeSpan PeriodicInterval = TimeSpan.FromMinutes(1f);

    [DataField, AutoNetworkedField]
    public TimeSpan PeriodicAfterThreshold = TimeSpan.FromSeconds(1f);

    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField, AutoNetworkedField]
    public TimeSpan NextPeriodic;
}

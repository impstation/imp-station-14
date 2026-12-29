using Content.Server._Impstation.StationEvents.Events;

namespace Content.Server._Impstation.StationEvents.Components;

[RegisterComponent, Access(typeof(EndRoundRule))]
public sealed partial class EndRoundRuleComponent : Component;

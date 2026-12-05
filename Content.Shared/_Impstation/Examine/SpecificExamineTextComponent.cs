using Content.Shared.Whitelist;

namespace Content.Shared._Impstation.Examine;

[RegisterComponent, Access(typeof(SpecificExamineTextSystem))]
public sealed partial class SpecificExamineTextComponent : Component
{
    [DataField(required: true)]
    public EntityWhitelist Whitelist;

    [DataField(required: true)]
    public LocId Message;
}

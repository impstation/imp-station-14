using Content.Shared.Whitelist;

namespace Content.Shared._Impstation.Examine;

[RegisterComponent, Access(typeof(SpecificExamineTextSystem))]
public sealed partial class SpecificExamineTextComponent : Component
{
    [DataField]
    public EntityWhitelist? Whitelist;

    [DataField]
    public EntityWhitelist? Blacklist;

    [DataField(required: true)]
    public LocId Message;
}

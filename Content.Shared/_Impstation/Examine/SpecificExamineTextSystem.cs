using Content.Shared.Examine;
using Content.Shared.Whitelist;

namespace Content.Shared._Impstation.Examine;

public sealed partial class SpecificExamineTextSystem : EntitySystem
{
    [Dependency] private readonly EntityWhitelistSystem _whitelist = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SpecificExamineTextComponent, ExaminedEvent>(OnExamined);
    }

    private void OnExamined(Entity<SpecificExamineTextComponent> ent, ref ExaminedEvent args)
    {
        if (_whitelist.CheckBoth(args.Examiner, ent.Comp.Blacklist, ent.Comp.Whitelist))
        {
            args.PushMarkup(Loc.GetString(ent.Comp.Message));
        }
    }
}

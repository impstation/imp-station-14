using Content.Shared.Roles;
using Content.Shared.Actions;
using Robust.Shared.Prototypes;

namespace Content.Server._Impstation.Jobs;

public sealed partial class AddActionSpecial : JobSpecial
{
    [DataField(required: true)]
    public HashSet<EntProtoId> Actions { get; private set; } = new();

    /// <summary>
    /// If this is true then existing components will be removed and replaced with these ones.
    /// </summary>
    [DataField]
    public bool RemoveExisting = true;

    public override void AfterEquip(EntityUid mob)
    {
        var entMan = IoCManager.Resolve<IEntityManager>();
        var actionSystem = entMan.System<SharedActionsSystem>();
        foreach (var action in Actions)
        {
            actionSystem.AddAction(mob, action);
        }
    }
}

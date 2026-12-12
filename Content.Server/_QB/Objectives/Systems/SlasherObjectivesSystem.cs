using Content.Server.Objectives.Components;
using Content.Shared.Objectives.Components;
using Robust.Shared.GameObjects;
using Content.Server.QB.GameTicking.Rules;

namespace Content.Server.Objectives.Systems;

/// <summary>
/// Tracks progress for fixed Slasher objectives:
/// meathooks placed, effigy placed, and soul fragments fed.
/// </summary>
public sealed class SlasherObjectivesSystem : EntitySystem
{
    [Dependency] private readonly SlasherRuleSystem _rule = default!;

    /// <summary>Registers progress handlers for the three tracked Slasher objectives.</summary>
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<SlasherMeathookConditionComponent, ObjectiveGetProgressEvent>(OnMeathookProgress);
        SubscribeLocalEvent<SlasherEffigyConditionComponent, ObjectiveGetProgressEvent>(OnEffigyProgress);
        SubscribeLocalEvent<SlasherFeedEffigyConditionComponent, ObjectiveGetProgressEvent>(OnFeedProgress);
    }

    /// <summary>Reports how many of the required meathooks have been placed.</summary>
    private void OnMeathookProgress(Entity<SlasherMeathookConditionComponent> ent, ref ObjectiveGetProgressEvent args)
    {
        if (!_rule.TryGetActiveRule(out var rule))
        {
            args.Progress = 0f;
            return;
        }

        args.Progress = ent.Comp.Required <= 0
            ? 1f
            : MathF.Min(rule.Comp.MeathookCount / (float)ent.Comp.Required, 1f);
    }

    /// <summary>Credits the first effigy placement even if the crew later destroys it.</summary>
    private void OnEffigyProgress(Entity<SlasherEffigyConditionComponent> ent, ref ObjectiveGetProgressEvent args)
    {
        if (!_rule.TryGetActiveRule(out var rule))
        {
            args.Progress = 0f;
            return;
        }

        args.Progress = rule.Comp.EffigyPlacedEver ? 1f : 0f;
    }

    /// <summary>Reports ritual progress against the round's scaled fragment goal.</summary>
    private void OnFeedProgress(Entity<SlasherFeedEffigyConditionComponent> ent, ref ObjectiveGetProgressEvent args)
    {
        if (!_rule.TryGetActiveRule(out var rule))
        {
            args.Progress = 0f;
            return;
        }

        var target = rule.Comp.TargetInsertions;
        args.Progress = target <= 0
            ? 1f
            : MathF.Min(rule.Comp.FragmentInsertions / (float)target, 1f);
    }
}
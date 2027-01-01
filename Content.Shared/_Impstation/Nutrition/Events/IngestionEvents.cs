using Content.Shared.Chemistry.Components;

namespace Content.Shared._Impstation.Nutrition.Events;

[ByRefEvent]
public record struct IngestedSubstanceEvent(EntityUid Substance, Solution Split)
{
    // Has this eaten event been handled? Used to prevent duplicate flavor popups and sound effects.
    public bool Handled;
}

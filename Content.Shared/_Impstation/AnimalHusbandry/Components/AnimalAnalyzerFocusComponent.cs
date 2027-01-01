namespace Content.Shared._Impstation.AnimalHusbandry.Components;

/// <summary>
///     Used for marking an entity as tracked by an Animal Analyzer.
/// </summary>
[RegisterComponent]
public sealed partial class AnimalAnalyzerFocusComponent : Component
{
    /// <summary>
    ///     The Analyzer watching us.
    /// </summary>
    [ViewVariables] public EntityUid FocusedAnalyzer;
}

using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.AnimalHusbandry.Components;

/// <summary>
///     Contains the settings for our Animal Analyzer.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class AnimalAnalyzerComponent : Component
{
    /// <summary>
    ///     The length of time the scan takes.
    /// </summary>
    [DataField]
    public TimeSpan ScanDelay = TimeSpan.FromSeconds(1);

    /// <summary>
    ///     Sound played on scan.
    /// </summary>
    [DataField]
    public SoundSpecifier ScanningEndSound = new SoundPathSpecifier("/Audio/Items/Medical/healthscanner.ogg");

    /// <summary>
    ///     The user of the scanner.
    /// </summary>
    [ViewVariables, AutoNetworkedField]
    public EntityUid? User;

    /// <summary>
    ///     The entity we've scanned.
    /// </summary>
    [ViewVariables, AutoNetworkedField]
    public EntityUid? Scanned;

    /// <summary>
    ///     The base prototype for the entity we've scanned.
    /// </summary>
    [ViewVariables, AutoNetworkedField]
    public EntProtoId? ScannedProto;
}

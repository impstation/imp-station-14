using Robust.Shared.GameStates;
using Robust.Shared.Serialization;
using Robust.Shared.Prototypes;
using Content.Shared.Anomaly;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Eye;
using Content.Shared.QB.Slasher.Prototypes;
using Robust.Shared.Audio;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared.QB.Slasher.Components;

/// <summary>
/// Effigy shared state.
/// </summary>
[RegisterComponent, NetworkedComponent]
[AutoGenerateComponentState, AutoGenerateComponentPause]
public sealed partial class SlasherEffigyComponent : Component
{
    /// <summary>
    /// Visibility layer for hidden effigies.
    /// Keep this in sync with the effigy prototype.
    /// </summary>
    public const int LayerMask  = (int)VisibilityFlags.Slasher;

    /// <summary>Whether the effigy is currently visible to crew.</summary>
    [DataField, AutoNetworkedField]
    public bool Revealed;

    /// <summary>Number of successful fragment insertions shown in the effigy's ritual progress.</summary>
    [DataField, AutoNetworkedField]
    public int Insertions;

    /// <summary>
    /// Particle type currently needed to disrupt the effigy.
    /// This rerolls each time the effigy is revealed.
    /// </summary>
    [DataField, AutoNetworkedField]
    public AnomalousParticleType RequiredContainmentParticle = AnomalousParticleType.Delta;

    /// <summary>
    /// Structural damage from a matching particle hit while revealed.
    /// </summary>
    [DataField]
    public float MatchingParticleDamage = 10f;

    /// <summary>How long the do-after takes when inserting a soul fragment.</summary>
    [DataField]
    public TimeSpan InsertDoAfterDuration = TimeSpan.FromSeconds(10f);

    /// <summary>How long the effigy stays revealed (vulnerable) after receiving a fragment.</summary>
    [DataField]
    public TimeSpan VulnerabilityDuration = TimeSpan.FromSeconds(30f);

    /// <summary>Damage healed on the inserting Slasher per successful fragment insertion.</summary>
    [DataField]
    public float HealPerFragment = 50f;

    /// <summary>
    /// Damage groups healed on a successful feed.
    /// </summary>
    [DataField]
    public ProtoId<DamageGroupPrototype>[] HealDamageGroups = { "Brute", "Burn" };

    /// <summary>
    /// Damage threshold for the "effigy under attack" warning.
    /// </summary>
    [DataField]
    public float DamagedWarningThreshold = 200f;

    /// <summary>
    /// Delay before the victory sequence starts.
    /// </summary>
    [DataField]
    public TimeSpan VictorySequenceDelay = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Sound played when the effigy is destroyed.
    /// </summary>
    [DataField]
    public SoundSpecifier EffigyDestroyedSound = new SoundPathSpecifier("/Audio/Items/Anomaly/shadow_crit.ogg", AudioParams.Default.WithVolume(5f));

    /// <summary>
    /// Particle types crew can roll for effigy disruption.
    /// </summary>
    [DataField]
    public AnomalousParticleType[] DisruptionParticleTypes=
    {
        AnomalousParticleType.Delta,
        AnomalousParticleType.Epsilon,
        AnomalousParticleType.Zeta,
        AnomalousParticleType.Sigma,
    };

    /// <summary>
    /// Fragments remaining when the final phase starts.
    /// Example: 2 means trigger at target minus 2 insertions.
    /// </summary>
    [DataField]
    public int FinalPhaseFragmentsRemaining = 2;

    /// <summary>
    /// Damage types that can affect the effigy while revealed.
    /// Hidden effigies ignore damage.
    /// </summary>
    [DataField]
    public HashSet<string> RevealedDamageTypes = new()
    {
        "Heat",
        "Structural",
    };

    /// <summary>Whether moving cancels the insert do-after.</summary>
    [DataField]
    public bool BreakOnMove = true;

    /// <summary>Whether hand-interacting cancels the insert do-after.</summary>
    [DataField]
    public bool BreakOnHandInteract = true;

    /// <summary>Server deadline for hiding the effigy again, or null when no reveal is timed.</summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan? VulnerableUntil;

    /// <summary>
    /// Server-only: when true, the effigy is permanently revealed and should never auto-hide.
    /// Used once the ritual reaches the final two-fragments phase.
    /// </summary>
    [DataField]
    public bool PermanentlyRevealed;

    // --- Pulse effect configuration ---

    /// <summary>Chance (0–1) to roll a stationwide pulse after a successful feed.</summary>
    [DataField]
    public float PulseChance = 1f;

    /// <summary>
    /// Ritual progress at which a successful feed can trigger two pulses.
    /// </summary>
    [DataField]
    public float DoublePulseProgressThreshold = 0.5f;

    /// <summary>
    /// Reference to the pulse weights prototype that defines available pulse effects and their probabilities.
    /// </summary>
    [DataField]
    public ProtoId<PulseWeightsPrototype> PulseWeightsProto = "SlasherDefaultPulseWeights";

    /// <summary>Server-only: proto ID of the last triggered pulse effect; used to prevent immediate repeats.</summary>
    public EntProtoId? LastPulseEffect;
}

/// <summary>
/// Enumeration values for SlasherEffigyVisuals.
/// </summary>
[Serializable, NetSerializable]
public enum SlasherEffigyVisuals : byte
{
    Status,
}

/// <summary>
/// Enumeration values for SlasherEffigyStatus.
/// </summary>
[Serializable, NetSerializable]
public enum SlasherEffigyStatus : byte
{
    Hidden,
    Revealed,
}

/// <summary>
/// Defines a pulse effect and its relative weight for random selection.
/// </summary>
[Serializable, NetSerializable, DataDefinition]
public sealed partial class PulseWeightEntry
{
    /// <summary>Proto ID of the pulse game rule to trigger.</summary>
    [DataField(required: true)]
    public EntProtoId ProtoId = string.Empty;

    /// <summary>Relative weight (higher = more likely). Set to 0 to disable this pulse.</summary>
    [DataField]
    public int Weight = 20;

    /// <summary>
    /// Serialization constructor.
    /// </summary>
    public PulseWeightEntry() { }

    /// <summary>
    /// Creates a weighted pulse-rule entry.
    /// </summary>
    /// <param name="protoId">Pulse game-rule prototype to trigger.</param>
    /// <param name="weight">Relative selection weight for this pulse.</param>
    public PulseWeightEntry(EntProtoId protoId, int weight)
    {
        ProtoId = protoId;
        Weight = weight;
    }
}

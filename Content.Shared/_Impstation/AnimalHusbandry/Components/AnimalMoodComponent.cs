using Content.Shared._Impstation.AnimalHusbandry.Prototypes.Moods;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Impstation.AnimalHusbandry.Components;

/// <summary>
///     Component in charge of storing the data for an animals mood. <br/>
///     Moods primarily affect the breeding cycle by impacting what offspring can be had, but in the future could be used
///     for things like allowing animals to become aggressive when unhappy.
/// </summary>
[RegisterComponent, AutoGenerateComponentState, NetworkedComponent]
public sealed partial class AnimalMoodComponent : Component
{
    /// <summary>
    ///     Animal moods work through an integer all starting at 100. <br/>
    ///     The Mood Score starts at 100 and will slowly deplete overtime, making the animal swap between <see cref="MoodState"/>'s. <br/>
    ///     The thresholds for each <see cref="MoodState"/> is set in <see cref="MoodThresholds"/>.
    /// </summary>
    [ViewVariables]
    public float MoodScore = 80;

    /// <summary>
    ///     Contains the different mood states this animal can be in alongside their associated info.
    /// </summary>
    [ViewVariables, DataField]
    public Dictionary<MoodState, MoodStateInfo> Moods = new Dictionary<MoodState, MoodStateInfo>()
    {
        { MoodState.Miserable, new MoodStateInfo(-40, "animal-mood-miserable", "EffectSad") },
        { MoodState.Upset, new MoodStateInfo(-20, "animal-mood-upset", "EffectSad") },
        { MoodState.Neutral, new MoodStateInfo(0, "animal-mood-neutral", "EffectNeutral") },
        { MoodState.Happy, new MoodStateInfo(20, "animal-mood-happy", "EffectHappy") },
        { MoodState.Elated, new MoodStateInfo(40, "animal-mood-elated", "EffectHappy") },
    };

    /// <summary>
    ///     The animals different <see cref="MoodState"/> thresholds. Each time <see cref="MoodScore"/> lands in
    ///     one of these thresholds it will change the <see cref="CurrentMood"/> to match.
    /// </summary>
    [ViewVariables, DataField("moodStates")]
    public Dictionary<MoodState, int> MoodThresholds = new Dictionary<MoodState, int>
    {
        { MoodState.Miserable, -40 },
        { MoodState.Upset, -20 },
        { MoodState.Neutral, 0 },
        { MoodState.Happy, 20 },
        { MoodState.Elated, 40 },
    };

    /// <summary>
    ///     Contains the different localization strings for our animal moods.
    /// </summary>
    [ViewVariables, DataField]
    public Dictionary<MoodState, string> MoodLocals = new Dictionary<MoodState, string>
    {
        { MoodState.Miserable, "animal-mood-miserable" },
        { MoodState.Upset, "animal-mood-upset" },
        { MoodState.Neutral, "animal-mood-neutral" },
        { MoodState.Happy, "animal-mood-happy" },
        { MoodState.Elated, "animal-mood-elated" },
    };

    /// <summary>
    ///     The current modifiers affecting the animals mood.
    /// </summary>
    [ViewVariables]
    public Dictionary<string, Entity<AnimalMoodModifierComponent>> ActiveModifiers = new Dictionary<string, Entity<AnimalMoodModifierComponent>>();

    /// <summary>
    ///     The current mood the animal is feeling.
    /// </summary>
    [ViewVariables, AutoNetworkedField]
    public MoodState CurrentMood = MoodState.Neutral;

    /// <summary>
    ///     Effect spawned when having a neutral interaction
    /// </summary>
    /// <remarks>This is ReadWrite because Admins are freaks and like their toys.</remarks>>
    [ViewVariables(VVAccess.ReadWrite), DataField]
    public EntProtoId? NeutralReaction = "EffectNeutral";

    /// <summary>
    ///     Effect spawned when having a neutral interaction
    /// </summary>
    /// <remarks>This is ReadWrite because Admins are freaks and like their toys.</remarks>>
    [ViewVariables(VVAccess.ReadWrite), DataField]
    public EntProtoId? HappyReaction = "EffectHappy";

    /// <summary>
    ///     Effect spawned when having a neutral interaction
    /// </summary>
    /// <remarks>This is ReadWrite because Admins are freaks and like their toys.</remarks>>
    [ViewVariables(VVAccess.ReadWrite), DataField]
    public EntProtoId? SadReaction = "EffectSad";

    /// <summary>
    ///     The amount of mood regained when successfully pet.
    /// </summary>
    [ViewVariables, DataField]
    public EntProtoId? MoodGainOnPet = "MoodModPet";

    /// <summary>
    ///     The amount of mood regained when breeding
    /// </summary>
    [ViewVariables, DataField]
    public EntProtoId? MoodGainedOnBreed = "MoodModBreed";
}

[Serializable, NetSerializable]
public enum MoodState
{
    Elated,
    Happy,
    Neutral,
    Upset,
    Miserable
}

[Serializable, NetSerializable, DataDefinition]
public partial struct MoodStateInfo
{
    /// <summary>
    ///     The threshold we pass to be in this state
    /// </summary>
    [DataField]
    public int Threshold;

    /// <summary>
    ///     The examine text the animal displays in this state
    /// </summary>
    [DataField]
    public string Locale;

    /// <summary>
    ///     The animation that appears when entering this state
    /// </summary>
    [DataField]
    public EntProtoId? Popup;

    public MoodStateInfo(int threshold, string locale, EntProtoId? popup)
    {
        Threshold = threshold;
        Locale = locale;
        Popup = popup;
    }
}

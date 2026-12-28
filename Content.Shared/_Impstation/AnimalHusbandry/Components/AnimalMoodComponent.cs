using Content.Shared._Impstation.AnimalHusbandry.Prototypes.Moods;
using Robust.Shared.GameStates;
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
    ///     The cap for <see cref="MoodScore"/>.
    /// </summary>
    [ViewVariables]
    public int MoodScoreCap = 100;

    /// <summary>
    ///     The rate that an animals mood will decay.
    /// </summary>
    [DataField("decayRate")]
    public float MoodDecayRate = 1;

    /// <summary>
    ///     The animals different <see cref="MoodState"/> thresholds. Each time <see cref="MoodScore"/> lands in
    ///     one of these thresholds it will change the <see cref="CurrentMood"/> to match.
    /// </summary>
    [ViewVariables, DataField("moodStates")]
    public Dictionary<MoodState, int> MoodThresholds = new Dictionary<MoodState, int>
    {
        { MoodState.Miserable, 20 },
        { MoodState.Upset, 40 },
        { MoodState.Neutral, 60 },
        { MoodState.Happy, 80 },
        { MoodState.Elated, 100 },
    };

    /// <summary>
    ///     Contains the different localization strings for our animal moods.
    /// </summary>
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
    public Dictionary<string, MoodModifierPrototype> ActiveModifiers = new Dictionary<string, MoodModifierPrototype>();

    /// <summary>
    ///     The current mood the animal is feeling.
    /// </summary>
    [ViewVariables, AutoNetworkedField]
    public MoodState CurrentMood = MoodState.Neutral;

    /// <summary>
    ///     The amount of mood regained when successfully pet.
    /// </summary>
    [ViewVariables, DataField]
    public float MoodGainOnPet = 3;

    /// <summary>
    ///     The amount of mood regained when breeding
    /// </summary>
    [ViewVariables, DataField]
    public float MoodGainedOnBreed = 15;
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

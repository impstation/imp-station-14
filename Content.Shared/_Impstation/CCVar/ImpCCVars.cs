using Robust.Shared;
using Robust.Shared.Configuration;

namespace Content.Shared._Impstation.CCVar;

// ReSharper disable once InconsistentNaming
[CVarDefs]
public sealed class ImpCCVars : CVars
{
    /// <summary>
    /// Toggles the proximity warping effect on the singularity.
    /// This option is for people who generally do not mind motion, but find
    /// the singularity warping especially egregious.
    /// </summary>
    public static readonly CVarDef<bool> DisableSinguloWarping =
        CVarDef.Create("accessibility.disable_singulo_warping", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// Toggles the effects of weather on the client.
    /// This is a toggle because it is a photosensitivity concern.
    /// Please keep that in mind if you are touching this in the future.
    /// </summary>
    public static readonly CVarDef<bool> DisableWeather =
        CVarDef.Create("accessibility.disable_weather", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// </summary>
    /// Replaces the AI static camera effect with a plain black gradient.
    /// </summary>
    public static readonly CVarDef<bool> DisableAiStatic =
        CVarDef.Create("accessibility.disable_ai_static", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// </summary>
    /// Makes the Biomagnetic Polarization status effect polarity show as a large symbol ontop of the entity.
    /// </summary>
    public static readonly CVarDef<bool> EnableBiomagneticPolarizationSymbols =
        CVarDef.Create("accessibility.enable_biomagnetic_polarization_symbols", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// Disables the shader effect on plasma materials.
    /// </summary>
    public static readonly CVarDef<bool> DisablePlasmaShader =
        CVarDef.Create("accessibility.disable_plasma_shader", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// Disables the shader effect on uranium materials.
    /// </summary>
    public static readonly CVarDef<bool> DisableUraniumShader =
        CVarDef.Create("accessibility.disable_uranium_shader", false, CVar.CLIENTONLY | CVar.ARCHIVE);

    /// <summary>
    /// The number of shared moods to give thaven by default.
    /// </summary>
    public static readonly CVarDef<uint> ThavenSharedMoodCount =
        CVarDef.Create<uint>("thaven.shared_mood_count", 1, CVar.SERVERONLY);

    /// <summary>
    /// URL of the Discord webhook which will relay last messages before death.
    /// </summary>
    public static readonly CVarDef<string> DiscordLastMessageBeforeDeathWebhook =
        CVarDef.Create("discord.last_message_before_death_webhook", string.Empty, CVar.SERVERONLY | CVar.CONFIDENTIAL);

    /// <summary>
    /// A maximum length before an IC message is cut off in LastMessageBeforeDeathSystem during formatting.
    /// Can't be less than 1.
    /// Do not set this value above 2000, as that is the limit for discord webhook messages
    /// </summary>
    public static readonly CVarDef<int> DiscordLastMessageSystemMaxICLength =
        CVarDef.Create("discord.last_message_system_max_ic_length", 2000, CVar.SERVERONLY);

    /// <summary>
    /// A maximum length of a discord message that a webhook sends.
    /// Can't be more than 2000 and can't be less than 1.
    /// </summary>
    public static readonly CVarDef<int> DiscordLastMessageSystemMaxMessageLength =
        CVarDef.Create("discord.last_message_system_max_message_length", 2000, CVar.SERVERONLY);

    /// <summary>
    /// A maximum amount of a discord messages that a webhook sends in one batch.
    /// </summary>
    public static readonly CVarDef<int> DiscordLastMessageSystemMaxMessageBatch =
        CVarDef.Create("discord.last_message_system_max_message_batch", 15, CVar.SERVERONLY);

    /// <summary>
    /// Delay in milliseconds between each message the discord webhook sends.
    /// </summary>
    public static readonly CVarDef<int> DiscordLastMessageSystemMessageDelay =
        CVarDef.Create("discord.last_message_system_message_delay", 2000, CVar.SERVERONLY);

    /// <summary>
    /// If a maximum amount of messages per batch has been reached, we wait this amount of time (in milliseconds) to send what's left.
    /// </summary>
    public static readonly CVarDef<int> DiscordLastMessageSystemMaxMessageBatchOverflowDelay =
        CVarDef.Create("discord.last_message_system_max_message_batch_overflow_delay", 60000, CVar.SERVERONLY);

    /// <summary>
    ///     If true, antag selection will prioritize players with less antag time.
    /// </summary>
    public static readonly CVarDef<bool> AntagPlaytimeBiasing =
        CVarDef.Create("antag.play_time_biasing", false, CVar.SERVERONLY);

    /// <summary>
    ///     The interval in seconds in which animal husbandry-related systems will update, for performance reasons.
    /// </summary>
    public static readonly CVarDef<float> AnimalHusbandryUpdateInterval =
        CVarDef.Create("husbandry.update_rate", 1.0f, CVar.SERVERONLY);

    /// <summary>
    ///     The maximum amount of breedable animals that can exist in <see cref="BreedableLimitRange"/>.
    ///     If there are too many breedable animals in this range, then breeding in that area will pause.
    /// </summary>
    /// <remarks>
    ///     If this is set to `-1`, then there is no breedable animal limit.
    /// </remarks>
    public static readonly CVarDef<int> MaxBreedableAnimalsCount =
        CVarDef.Create("husbandry.max_breedable_animals", 15, CVar.SERVERONLY);

    /// <summary>
    ///     The range that <see cref="MaxBreedableAnimalsCount"/> will use to check against the limit.
    /// </summary>
    /// <remarks>
    ///     If this is set to `-1`, then there is no range limit.
    /// </remarks>
    public static readonly CVarDef<float> BreedableLimitRange =
        CVarDef.Create("husbandry.breed_limit_range", 10.0f, CVar.SERVERONLY);

    /// </summary>
    ///     If true, random characters made with "ic.random_characters" can be non-roundstart species.
    /// </summary>
    public static readonly CVarDef<bool> ICRandomSpeciesRandomViable =
        CVarDef.Create("ic.random_species_random_viable", true, CVar.SERVERONLY);

    /// <summary>
    /// How many characters the notifier text can be.
    /// </summary>
    public static readonly CVarDef<int> NotifierFreetextMaxLength =
        CVarDef.Create("notifier.freetext_max_length", 1000, CVar.REPLICATED | CVar.SERVER);
        
}

using Content.Shared.Atmos;
using Content.Shared.EntityEffects;
using Content.Shared.GameTicking.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype.Array;

namespace Content.Shared._Impstation.Supermatter.Prototypes;

/// <summary>
/// This is a prototype for Supermatter Delaminations
/// </summary>
[Prototype]
public sealed partial class SupermatterDelaminationPrototype : IPrototype, IInheritingPrototype
{
    /// <inheritdoc/>
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <inheritdoc/>
    [ParentDataField(typeof(AbstractPrototypeIdArraySerializer<SupermatterDelaminationPrototype>))]
    public string[]? Parents { get; private set; }

    /// <inheritdoc/>
    [NeverPushInheritance, AbstractDataField]
    public bool Abstract { get; private set; }

    /// <summary>
    /// The requirements for this delamination to occur. All non-null requirements must be met for this delamination to be valid.
    /// </summary>
    [DataField, AlwaysPushInheritance]
    public SupermatterDelaminationRequirements Requirements;

    /// <summary>
    /// The GameRules to be added after delamination.
    /// </summary>
    [DataField, AlwaysPushInheritance]
    public EntProtoId<GameRuleComponent>[] GameRules = [];

    /// <summary>
    /// The effects that will be applied to all mobs when this delamination occurs.
    /// </summary>
    [DataField, AlwaysPushInheritance]
    public EntityEffect[] MobEffects = [];

    /// <summary>
    /// The effects that will be applied to the supermatter entity when this delamination occurs.
    /// </summary>
    [DataField, AlwaysPushInheritance]
    public EntityEffect[] SupermatterEffects = [];

    /// <summary>
    /// The threshold message that the supermatter will say when the supermatter is actively taking damage.
    /// </summary>
    [DataField]
    public LocId? WarningMessage;

    /// <summary>
    /// The message that the supermatter will say when this delamination is announced.
    /// </summary>
    [DataField]
    public LocId? DelaminationAnnouncementMessage;

    /// <summary>
    /// The message that all players receive when the supermatter delamination occurs.
    /// </summary>
    [DataField]
    public LocId? DelaminationPlayerMessage;
}

[DataDefinition]
public readonly partial record struct SupermatterDelaminationRequirements
{
    /// <summary>
    /// The minimum power required for this delamination to occur. If null, there is no minimum.
    /// </summary>
    [DataField]
    public float? MinPower { get; init; }

    /// <summary>
    /// The maximum power required for this delamination to occur. If null, there is no maximum.
    /// </summary>
    [DataField]
    public float? MaxPower { get; init; }

    /// <summary>
    /// The minimum moles of absorbed gas required for this delamination to occur. If null, there is no minimum.
    /// </summary>
    [DataField]
    public float? MinMoles { get; init; }

    /// <summary>
    /// The maximum moles of absorbed gas required for this delamination to occur. If null, there is no maximum.
    /// </summary>
    [DataField]
    public float? MaxMoles { get; init; }

    /// <summary>
    /// The minimum ratio from 0 to 1 of each gas required for this delamination to occur. If null, there is no minimum.
    /// </summary>
    [DataField]
    public Dictionary<Gas, float>? MinGasRatio { get; init; }
}

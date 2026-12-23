using Content.Shared.Access;
using Content.Shared.DeviceLinking;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Impstation.PersonalEconomy.Components;

/// <summary>
/// This stores the destination account, charge & reason for a PoS system.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class PoSSystemComponent : Component
{
    /// <summary>
    ///     The account that owns this PoS.
    /// </summary>
    [AutoNetworkedField]
    public AccountNumber OwnerAccount = 0;

    /// <summary>
    ///     The account receiving funds from this PoS.
    /// </summary>
    [AutoNetworkedField]
    public AccountNumber RecipientAccount = 0;

    /// <summary>
    ///     The amount charged on sale.
    /// </summary>
    [AutoNetworkedField]
    public int Amount = 0;

    /// <summary>
    ///     The reason for the transaction.
    /// </summary>
    [AutoNetworkedField]
    public string Reason = "";

    /// <summary>
    ///     Merchant name, so it just doesn't show an account number.
    /// </summary>
    [AutoNetworkedField]
    public string MerchantName = "";

    /// <summary>
    ///     The entity that unlocked the PoS.
    /// </summary>
    [ViewVariables]
    public EntityUid? UnlockedBy;

    /// <summary>
    ///     The station the PoS is linked to.
    /// </summary>
    [AutoNetworkedField]
    public bool StationLinked;

    /// <summary>
    ///     The access required to link the PoS.
    /// </summary>
    [DataField]
    public ProtoId<AccessLevelPrototype> StationLinkAccess = "Command";

    /// <summary>
    ///     Device-link ports pulsed on a sale, so the POS can be wired to stuff (imagine a bomb lol)
    /// </summary>
    [DataField]
    public ProtoId<SourcePortPrototype> SuccessPort = "POSTransactionSucceeded";

    /// <summary>
    ///     The port we fail on.
    /// </summary>
    [DataField]
    public ProtoId<SourcePortPrototype> FailPort = "POSTransactionFailed";

    /// <summary>
    ///     Played at the POS when a sale goes through.
    /// </summary>
    [DataField]
    public SoundSpecifier? PurchaseSound = new SoundPathSpecifier("/Audio/Effects/kaching.ogg");

    /// <summary>
    ///     Played at the POS when a sale is declined.
    /// </summary>
    [DataField]
    public SoundSpecifier? DeclineSound = new SoundPathSpecifier("/Audio/Machines/buzz-sigh.ogg");
}

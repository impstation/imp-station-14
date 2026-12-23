using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.PersonalEconomy.Components;

/// <summary>
/// A computer that converts spesos to scrip and vice versa
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class CurrencyExchangeComponent : Component
{
    /// <summary>
    ///     Slot the cash we're converting goes into.
    /// </summary>
    [DataField]
    public string CashSlotId = "cash_slot";

    /// <summary>
    ///     The % taken from each conversion.
    /// </summary>
    [DataField, AutoNetworkedField]
    public int TaxPercent = 10;

    /// <summary>
    ///     Calculates the conversion between Scrip and Spesos.
    /// </summary>
    /// <param name="count">The amount being converted.</param>
    /// <param name="inputIsScrip">Tells us which to convert.</param>
    /// <param name="taxPercent">The % of the conversion we take.</param>
    /// <param name="scripPerSpeso">The amount of Scrip per 1 Spesos.</param>
    /// <returns>The new amount.</returns>
    public static int ComputeConversion(int count, bool inputIsScrip, int taxPercent, int scripPerSpeso)
    {
        if (scripPerSpeso <= 0)
            return 0;

        var afterTax = 100 - taxPercent;
        var result = inputIsScrip
            ? (long) count * afterTax / (100L * scripPerSpeso) // scrip 2 spesos
            : (long) count * scripPerSpeso * afterTax / 100;   // spesos 2 scrip
        return (int) Math.Min(result, int.MaxValue);
    }
}

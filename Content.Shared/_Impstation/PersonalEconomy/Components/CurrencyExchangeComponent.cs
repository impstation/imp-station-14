using Robust.Shared.GameStates;

namespace Content.Shared._Impstation.PersonalEconomy.Components;

/// <summary>
/// A computer that converts spesos to scrip and vice versa
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class CurrencyExchangeComponent : Component
{
    // slot the cash to convert goes in
    [DataField]
    public string CashSlotId = "cash_slot";

    // percentage skimmed off each conversion
    [DataField, AutoNetworkedField]
    public int TaxPercent = 10;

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

namespace PaddleBilling.NET.Models;

/// <summary>Trial period to set when creating a price.</summary>
public sealed class PriceTrialDurationCreate
{
    /// <summary>Unit of time.</summary>
    public required DurationInterval Interval { get; set; }

    /// <summary>Amount of time.</summary>
    public required int Frequency { get; set; }

    /// <summary>Whether this price requires a payment method (true) or not (false) when trialing. If false, customers can sign up for subscription without entering their payment details, often referred to as a 'cardless trial.'</summary>
    public bool? RequiresPaymentMethod { get; set; }

    /// <summary>A representation of monetary value unformatted in the lowest denomination with optional currency code.</summary>
    public MoneyOptionalCurrency? UnitPrice { get; set; }

    /// <summary>List of unit price overrides for trial pricing. Use to override base trial price with a custom trial price and currency for a country or group of countries.</summary>
    public IReadOnlyList<PriceTrialDurationCreateUnitPriceOverridesItem>? UnitPriceOverrides { get; set; }
}

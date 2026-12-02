namespace PaddleBilling.NET.Models;

/// <summary>Trial period for a price: the interval, frequency, and whether a payment method is required.</summary>
public sealed class PriceTrialDuration
{
    /// <summary>Unit of time.</summary>
    public DurationInterval? Interval { get; set; }

    /// <summary>Amount of time.</summary>
    public int? Frequency { get; set; }

    /// <summary>Whether this price requires a payment method (true) or not (false) when trialing. If false, customers can sign up for subscription without entering their payment details, often referred to as a 'cardless trial.'</summary>
    public bool? RequiresPaymentMethod { get; set; }

    /// <summary>A representation of monetary value unformatted in the lowest denomination with optional currency code.</summary>
    public MoneyOptionalCurrency? UnitPrice { get; set; }

    /// <summary>List of unit price overrides for trial pricing. Use to override base trial price with a custom trial price and currency for a country or group of countries.</summary>
    public IReadOnlyList<PriceTrialDurationUnitPriceOverridesItem>? UnitPriceOverrides { get; set; }
}

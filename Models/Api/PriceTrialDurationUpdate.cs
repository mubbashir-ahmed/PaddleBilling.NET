using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="PriceUpdate.TrialPeriod"/>.</summary>
public sealed class PriceTrialDurationUpdate
{
    /// <summary>Unit of time.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DurationInterval>? Interval { get; set; }

    /// <summary>Amount of time.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<int>? Frequency { get; set; }

    /// <summary>Whether this price requires a payment method (true) or not (false) when trialing. If false, customers can sign up for subscription without entering their payment details, often referred to as a 'cardless trial.'</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? RequiresPaymentMethod { get; set; }

    /// <summary>A representation of monetary value unformatted in the lowest denomination with optional currency code.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<MoneyOptionalCurrency>? UnitPrice { get; set; }

    /// <summary>List of unit price overrides for trial pricing. Use to override base trial price with a custom trial price and currency for a country or group of countries.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<IReadOnlyList<PriceTrialDurationUpdateUnitPriceOverridesItem>>? UnitPriceOverrides { get; set; }
}

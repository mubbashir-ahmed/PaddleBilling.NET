using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Override price for the trial period. Customers located in the listed countries are charged the override price during the trial.</summary>
public sealed class PriceTrialDurationUpdateUnitPriceOverridesItem
{
    /// <summary>Supported two-letter ISO 3166-1 alpha-2 country code. Customers located in the listed countries are charged the override price.</summary>
    public required IReadOnlyList<CountryCode> CountryCodes { get; set; }

    /// <summary>Override price. This price applies to customers located in the countries for this unit price override.</summary>
    public required MoneyOptionalCurrency UnitPrice { get; set; }
}

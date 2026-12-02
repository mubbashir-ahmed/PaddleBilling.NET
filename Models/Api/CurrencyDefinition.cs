namespace PaddleBilling.NET.Models;

/// <summary>Metadata about a currency that Paddle supports.</summary>
public sealed class CurrencyDefinition
{
    /// <summary>Three-letter ISO 4217 code for the currency.</summary>
    public CurrencyCode? Code { get; set; }

    /// <summary>Full name of the currency.</summary>
    public string? Name { get; set; }

    /// <summary>The number of decimal places in the common notation of the currency.</summary>
    public int? DecimalPlaces { get; set; }

    /// <summary>Whether you can hold your balance in this currency. You can set your balance currency in the dashboard.</summary>
    public bool? CanBeBalance { get; set; }

    /// <summary>Countries where this currency is used for automatic price conversion. Only includes countries that Paddle supports sales to. You can set up automatic currency conversion in the dashboard.</summary>
    public IReadOnlyList<CountryCodeSupported>? ApplicableCountries { get; set; }

    /// <summary>Minimum charge for this currency in the lowest denomination for this currency, for example 10 USD = 1000 (cents). Payment can't be attempted for a transaction or checkout below this amount.</summary>
    public string? MinimumPaymentAmount { get; set; }
}

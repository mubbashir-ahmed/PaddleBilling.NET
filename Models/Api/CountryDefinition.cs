using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Metadata about a country that Paddle knows about.</summary>
public sealed class CountryDefinition
{
    /// <summary>Two-letter code for the country. Typically an ISO 3166-1 alpha-2 code, though Paddle uses a small number of codes that ISO doesn't currently assign.</summary>
    public CountryCode? Iso { get; set; }

    /// <summary>Three-letter code for the country. Typically an ISO 3166-1 alpha-3 code, though Paddle uses a small number of codes that ISO doesn't currently assign.</summary>
    public CountryCodeIso3? Iso3 { get; set; }

    /// <summary>Formal English name of the country, in uppercase ASCII characters only. Typically the ISO 3166-1 name. Use printable_name for display.</summary>
    public string? Name { get; set; }

    /// <summary>Common English name of the country, formatted for display.</summary>
    public string? PrintableName { get; set; }

    /// <summary>Whether Paddle requires a postal code as part of addresses in this country.</summary>
    public bool? UsesPostalCode { get; set; }

    /// <summary>Currency used for automatic price conversion when the customer is in this country.</summary>
    public CurrencyCode? TransactionCurrency { get; set; }

    /// <summary>Default payout currency for this country. You can set your payout currency in the dashboard, so it may differ from this default.</summary>
    public CurrencyCodePayout? PayoutCurrency { get; set; }

    /// <summary>Whether Paddle supports sales to customers in this country. false means sales aren't permitted. This typically means a country is restricted by sanctions or policy, uses a withdrawn ISO 3166-1 code, or has no commercial applicability. Other risk and compliance checks may still prevent an individual sale.</summary>
    public bool? AllowSales { get; set; }

    /// <summary>Whether Paddle holds region data for this country. Regions are only defined where sales are restricted below country level.</summary>
    public bool? HasRegions { get; set; }

    /// <summary>How tax is presented for prices to customers in this country by default.</summary>
    public CountryDefinitionTaxMode? TaxMode { get; set; }
}

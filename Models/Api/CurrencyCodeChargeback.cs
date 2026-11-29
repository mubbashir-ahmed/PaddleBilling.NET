using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Three-letter ISO 4217 currency code for chargeback fees.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CurrencyCodeChargeback>))]
public enum CurrencyCodeChargeback
{
    /// <summary>Australian Dollar</summary>
    [JsonStringEnumMemberName("AUD")]
    AUD,

    /// <summary>Canadian Dollar</summary>
    [JsonStringEnumMemberName("CAD")]
    CAD,

    /// <summary>Euro</summary>
    [JsonStringEnumMemberName("EUR")]
    EUR,

    /// <summary>Pound Sterling</summary>
    [JsonStringEnumMemberName("GBP")]
    GBP,

    /// <summary>United States Dollar</summary>
    [JsonStringEnumMemberName("USD")]
    USD,
}

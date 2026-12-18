using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Three-letter ISO 4217 currency code for chargeback fees.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CurrencyCodeChargeback>))]
public enum CurrencyCodeChargeback
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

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

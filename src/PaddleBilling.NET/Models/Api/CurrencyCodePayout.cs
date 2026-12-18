using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Supported three-letter ISO 4217 currency code for payouts from Paddle.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CurrencyCodePayout>))]
public enum CurrencyCodePayout
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Australian Dollar</summary>
    [JsonStringEnumMemberName("AUD")]
    AUD,

    /// <summary>Canadian Dollar</summary>
    [JsonStringEnumMemberName("CAD")]
    CAD,

    /// <summary>Swiss Franc</summary>
    [JsonStringEnumMemberName("CHF")]
    CHF,

    /// <summary>Chinese Yuan</summary>
    [JsonStringEnumMemberName("CNY")]
    CNY,

    /// <summary>Czech Koruna</summary>
    [JsonStringEnumMemberName("CZK")]
    CZK,

    /// <summary>Danish Krone</summary>
    [JsonStringEnumMemberName("DKK")]
    DKK,

    /// <summary>Euro</summary>
    [JsonStringEnumMemberName("EUR")]
    EUR,

    /// <summary>Pound Sterling</summary>
    [JsonStringEnumMemberName("GBP")]
    GBP,

    /// <summary>Hungarian Forint</summary>
    [JsonStringEnumMemberName("HUF")]
    HUF,

    /// <summary>Polish Zloty</summary>
    [JsonStringEnumMemberName("PLN")]
    PLN,

    /// <summary>Swedish Krona</summary>
    [JsonStringEnumMemberName("SEK")]
    SEK,

    /// <summary>United States Dollar</summary>
    [JsonStringEnumMemberName("USD")]
    USD,

    /// <summary>South African Rand</summary>
    [JsonStringEnumMemberName("ZAR")]
    ZAR,
}

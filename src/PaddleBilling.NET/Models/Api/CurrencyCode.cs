using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Supported three-letter ISO 4217 currency code.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CurrencyCode>))]
public enum CurrencyCode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>United States Dollar</summary>
    [JsonStringEnumMemberName("USD")]
    USD,

    /// <summary>Euro</summary>
    [JsonStringEnumMemberName("EUR")]
    EUR,

    /// <summary>Pound Sterling</summary>
    [JsonStringEnumMemberName("GBP")]
    GBP,

    /// <summary>Japanese Yen</summary>
    [JsonStringEnumMemberName("JPY")]
    JPY,

    /// <summary>Australian Dollar</summary>
    [JsonStringEnumMemberName("AUD")]
    AUD,

    /// <summary>Canadian Dollar</summary>
    [JsonStringEnumMemberName("CAD")]
    CAD,

    /// <summary>Swiss Franc</summary>
    [JsonStringEnumMemberName("CHF")]
    CHF,

    /// <summary>Hong Kong Dollar</summary>
    [JsonStringEnumMemberName("HKD")]
    HKD,

    /// <summary>Singapore Dollar</summary>
    [JsonStringEnumMemberName("SGD")]
    SGD,

    /// <summary>Swedish Krona</summary>
    [JsonStringEnumMemberName("SEK")]
    SEK,

    /// <summary>Argentine Peso</summary>
    [JsonStringEnumMemberName("ARS")]
    ARS,

    /// <summary>Brazilian Real</summary>
    [JsonStringEnumMemberName("BRL")]
    BRL,

    /// <summary>Chilean Peso</summary>
    [JsonStringEnumMemberName("CLP")]
    CLP,

    /// <summary>Chinese Yuan</summary>
    [JsonStringEnumMemberName("CNY")]
    CNY,

    /// <summary>Colombian Peso</summary>
    [JsonStringEnumMemberName("COP")]
    COP,

    /// <summary>Czech Koruna</summary>
    [JsonStringEnumMemberName("CZK")]
    CZK,

    /// <summary>Danish Krone</summary>
    [JsonStringEnumMemberName("DKK")]
    DKK,

    /// <summary>Hungarian Forint</summary>
    [JsonStringEnumMemberName("HUF")]
    HUF,

    /// <summary>Israeli Shekel</summary>
    [JsonStringEnumMemberName("ILS")]
    ILS,

    /// <summary>Indian Rupee</summary>
    [JsonStringEnumMemberName("INR")]
    INR,

    /// <summary>South Korean Won</summary>
    [JsonStringEnumMemberName("KRW")]
    KRW,

    /// <summary>Mexican Peso</summary>
    [JsonStringEnumMemberName("MXN")]
    MXN,

    /// <summary>Norwegian Krone</summary>
    [JsonStringEnumMemberName("NOK")]
    NOK,

    /// <summary>New Zealand Dollar</summary>
    [JsonStringEnumMemberName("NZD")]
    NZD,

    /// <summary>Peruvian Sol</summary>
    [JsonStringEnumMemberName("PEN")]
    PEN,

    /// <summary>Polish Zloty</summary>
    [JsonStringEnumMemberName("PLN")]
    PLN,

    /// <summary>Russian Ruble</summary>
    [JsonStringEnumMemberName("RUB")]
    RUB,

    /// <summary>Thai Baht</summary>
    [JsonStringEnumMemberName("THB")]
    THB,

    /// <summary>Turkish Lira</summary>
    [JsonStringEnumMemberName("TRY")]
    TRY,

    /// <summary>New Taiwan Dollar</summary>
    [JsonStringEnumMemberName("TWD")]
    TWD,

    /// <summary>Ukrainian Hryvnia</summary>
    [JsonStringEnumMemberName("UAH")]
    UAH,

    /// <summary>Vietnamese Dong</summary>
    [JsonStringEnumMemberName("VND")]
    VND,

    /// <summary>South African Rand</summary>
    [JsonStringEnumMemberName("ZAR")]
    ZAR,
}

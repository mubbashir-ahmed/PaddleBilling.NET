using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Two-letter code for a country that Paddle doesn't support sales to. Typically an ISO 3166-1 alpha-2 code, though Paddle uses a small number of codes that ISO doesn't currently assign.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CountryCodeNonSupported>))]
public enum CountryCodeNonSupported
{
    /// <summary>Afghanistan</summary>
    [JsonStringEnumMemberName("AF")]
    AF,

    /// <summary>Antarctica</summary>
    [JsonStringEnumMemberName("AQ")]
    AQ,

    /// <summary>Netherlands Antilles. Withdrawn ISO 3166-1 code, succeeded by BQ, CW and SX.</summary>
    [JsonStringEnumMemberName("AN")]
    AN,

    /// <summary>Belarus</summary>
    [JsonStringEnumMemberName("BY")]
    BY,

    /// <summary>Democratic Republic of Congo</summary>
    [JsonStringEnumMemberName("CD")]
    CD,

    /// <summary>Central African Republic</summary>
    [JsonStringEnumMemberName("CF")]
    CF,

    /// <summary>Cuba</summary>
    [JsonStringEnumMemberName("CU")]
    CU,

    /// <summary>Serbia and Montenegro. Withdrawn ISO 3166-1 code, succeeded by RS and ME.</summary>
    [JsonStringEnumMemberName("CS")]
    CS,

    /// <summary>Haiti</summary>
    [JsonStringEnumMemberName("HT")]
    HT,

    /// <summary>Iran</summary>
    [JsonStringEnumMemberName("IR")]
    IR,

    /// <summary>North Korea</summary>
    [JsonStringEnumMemberName("KP")]
    KP,

    /// <summary>Libya</summary>
    [JsonStringEnumMemberName("LY")]
    LY,

    /// <summary>Mali</summary>
    [JsonStringEnumMemberName("ML")]
    ML,

    /// <summary>Myanmar (Burma)</summary>
    [JsonStringEnumMemberName("MM")]
    MM,

    /// <summary>Nicaragua</summary>
    [JsonStringEnumMemberName("NI")]
    NI,

    /// <summary>Russia</summary>
    [JsonStringEnumMemberName("RU")]
    RU,

    /// <summary>Somalia</summary>
    [JsonStringEnumMemberName("SO")]
    SO,

    /// <summary>South Sudan</summary>
    [JsonStringEnumMemberName("SS")]
    SS,

    /// <summary>Sudan</summary>
    [JsonStringEnumMemberName("SD")]
    SD,

    /// <summary>Syria</summary>
    [JsonStringEnumMemberName("SY")]
    SY,

    /// <summary>Venezuela</summary>
    [JsonStringEnumMemberName("VE")]
    VE,

    /// <summary>Yemen</summary>
    [JsonStringEnumMemberName("YE")]
    YE,

    /// <summary>Zimbabwe</summary>
    [JsonStringEnumMemberName("ZW")]
    ZW,
}

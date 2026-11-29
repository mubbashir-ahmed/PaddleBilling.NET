using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Three-letter code for a country that Paddle doesn't support sales to. Typically an ISO 3166-1 alpha-3 code, though Paddle uses a small number of codes that ISO doesn't currently assign.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CountryCodeIso3NonSupported>))]
public enum CountryCodeIso3NonSupported
{
    /// <summary>Afghanistan</summary>
    [JsonStringEnumMemberName("AFG")]
    AFG,

    /// <summary>Netherlands Antilles. Withdrawn ISO 3166-1 code, succeeded by BQ, CW and SX.</summary>
    [JsonStringEnumMemberName("ANT")]
    ANT,

    /// <summary>Antarctica</summary>
    [JsonStringEnumMemberName("ATA")]
    ATA,

    /// <summary>Belarus</summary>
    [JsonStringEnumMemberName("BLR")]
    BLR,

    /// <summary>Central African Republic</summary>
    [JsonStringEnumMemberName("CAF")]
    CAF,

    /// <summary>Democratic Republic of Congo</summary>
    [JsonStringEnumMemberName("COD")]
    COD,

    /// <summary>Cuba</summary>
    [JsonStringEnumMemberName("CUB")]
    CUB,

    /// <summary>Haiti</summary>
    [JsonStringEnumMemberName("HTI")]
    HTI,

    /// <summary>Iran</summary>
    [JsonStringEnumMemberName("IRN")]
    IRN,

    /// <summary>Libya</summary>
    [JsonStringEnumMemberName("LBY")]
    LBY,

    /// <summary>Mali</summary>
    [JsonStringEnumMemberName("MLI")]
    MLI,

    /// <summary>Myanmar (Burma)</summary>
    [JsonStringEnumMemberName("MMR")]
    MMR,

    /// <summary>Nicaragua</summary>
    [JsonStringEnumMemberName("NIC")]
    NIC,

    /// <summary>North Korea</summary>
    [JsonStringEnumMemberName("PRK")]
    PRK,

    /// <summary>Russia</summary>
    [JsonStringEnumMemberName("RUS")]
    RUS,

    /// <summary>Serbia and Montenegro. Withdrawn ISO 3166-1 code, succeeded by RS and ME.</summary>
    [JsonStringEnumMemberName("SCG")]
    SCG,

    /// <summary>Sudan</summary>
    [JsonStringEnumMemberName("SDN")]
    SDN,

    /// <summary>Somalia</summary>
    [JsonStringEnumMemberName("SOM")]
    SOM,

    /// <summary>South Sudan</summary>
    [JsonStringEnumMemberName("SSD")]
    SSD,

    /// <summary>Syria</summary>
    [JsonStringEnumMemberName("SYR")]
    SYR,

    /// <summary>Venezuela</summary>
    [JsonStringEnumMemberName("VEN")]
    VEN,

    /// <summary>Yemen</summary>
    [JsonStringEnumMemberName("YEM")]
    YEM,

    /// <summary>Zimbabwe</summary>
    [JsonStringEnumMemberName("ZWE")]
    ZWE,
}

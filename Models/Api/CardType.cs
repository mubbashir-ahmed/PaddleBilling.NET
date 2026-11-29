using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of credit or debit card used to pay.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CardType>))]
public enum CardType
{
    /// <summary>American Express</summary>
    [JsonStringEnumMemberName("american_express")]
    AmericanExpress,

    /// <summary>Diners Club</summary>
    [JsonStringEnumMemberName("diners_club")]
    DinersClub,

    /// <summary>Discover Card</summary>
    [JsonStringEnumMemberName("discover")]
    Discover,

    /// <summary>JCB Card, popular in Japan</summary>
    [JsonStringEnumMemberName("jcb")]
    Jcb,

    /// <summary>Mada Card, popular in Saudi Arabia</summary>
    [JsonStringEnumMemberName("mada")]
    Mada,

    /// <summary>Maestro (debit card)</summary>
    [JsonStringEnumMemberName("maestro")]
    Maestro,

    /// <summary>Mastercard</summary>
    [JsonStringEnumMemberName("mastercard")]
    Mastercard,

    /// <summary>UnionPay, popular in China</summary>
    [JsonStringEnumMemberName("union_pay")]
    UnionPay,

    /// <summary>Card type unknown</summary>
    [JsonStringEnumMemberName("unknown")]
    Unknown,

    /// <summary>Visa</summary>
    [JsonStringEnumMemberName("visa")]
    Visa,
}

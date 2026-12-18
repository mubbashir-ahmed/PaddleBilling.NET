using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Value type of a metrics field, whether a dimension or a measure. Numeric values are returned as strings to preserve precision.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<MetricsFieldType>))]
public enum MetricsFieldType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>String value, such as an identifier or categorical value, e.g. a product ID or country code.</summary>
    [JsonStringEnumMemberName("string")]
    String,

    /// <summary>Integer value.</summary>
    [JsonStringEnumMemberName("integer")]
    Integer,

    /// <summary>Non-integer numeric value, such as a rate (returned as a string).</summary>
    [JsonStringEnumMemberName("decimal")]
    Decimal,

    /// <summary>Monetary value, denominated in the response currency_code (returned as a string).</summary>
    [JsonStringEnumMemberName("currency")]
    Currency,
}

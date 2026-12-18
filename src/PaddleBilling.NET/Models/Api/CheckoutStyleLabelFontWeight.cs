using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Weight of checkout field labels.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CheckoutStyleLabelFontWeight>))]
public enum CheckoutStyleLabelFontWeight
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>normal</summary>
    [JsonStringEnumMemberName("normal")]
    Normal,

    /// <summary>bold</summary>
    [JsonStringEnumMemberName("bold")]
    Bold,
}

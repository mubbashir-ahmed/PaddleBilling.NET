using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Where checkout field labels sit. On mobile, labels always show at the top left.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CheckoutStyleLabelPosition>))]
public enum CheckoutStyleLabelPosition
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>left</summary>
    [JsonStringEnumMemberName("left")]
    Left,

    /// <summary>top-left</summary>
    [JsonStringEnumMemberName("top-left")]
    TopLeft,
}

using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Kind of discount offered in a checkout recovery email.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CheckoutRecoveryDiscountType>))]
public enum CheckoutRecoveryDiscountType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Discount is a percentage of the transaction total.</summary>
    [JsonStringEnumMemberName("percentage")]
    Percentage,
}

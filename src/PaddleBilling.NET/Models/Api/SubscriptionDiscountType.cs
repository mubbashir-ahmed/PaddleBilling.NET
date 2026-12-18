using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether this discount applies for multiple billing periods.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionDiscountType>))]
public enum SubscriptionDiscountType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Discount applies to multiple billing periods.</summary>
    [JsonStringEnumMemberName("recurring")]
    Recurring,

    /// <summary>Discount applies to a single billing period only. Returned when a subscription is created in trial with a discount. The discount is removed from the subscription on renewal.</summary>
    [JsonStringEnumMemberName("one-off")]
    OneOff,
}

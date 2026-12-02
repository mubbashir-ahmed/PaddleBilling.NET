using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>The type of discount.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDiscountType>))]
public enum SubscriptionHistoryDiscountType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Discount applies to multiple billing periods.</summary>
    [JsonStringEnumMemberName("recurring")]
    Recurring,

    /// <summary>Discount applies to a single billing period.</summary>
    [JsonStringEnumMemberName("one-off")]
    OneOff,
}

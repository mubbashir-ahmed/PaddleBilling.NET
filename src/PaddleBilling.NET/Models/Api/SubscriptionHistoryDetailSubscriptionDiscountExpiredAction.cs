using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionDiscountExpiredAction>))]
public enum SubscriptionHistoryDetailSubscriptionDiscountExpiredAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A discount on the subscription reached its end date and expired.</summary>
    [JsonStringEnumMemberName("subscription_discount_expired")]
    SubscriptionDiscountExpired,
}

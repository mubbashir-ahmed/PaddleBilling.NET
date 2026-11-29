using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionDiscountExpiredAction>))]
public enum SubscriptionHistoryDetailSubscriptionDiscountExpiredAction
{
    /// <summary>A discount on the subscription reached its end date and expired.</summary>
    [JsonStringEnumMemberName("subscription_discount_expired")]
    SubscriptionDiscountExpired,
}

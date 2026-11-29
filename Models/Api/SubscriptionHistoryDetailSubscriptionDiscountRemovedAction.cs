using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionDiscountRemovedAction>))]
public enum SubscriptionHistoryDetailSubscriptionDiscountRemovedAction
{
    /// <summary>A discount was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_discount_removed")]
    SubscriptionDiscountRemoved,
}

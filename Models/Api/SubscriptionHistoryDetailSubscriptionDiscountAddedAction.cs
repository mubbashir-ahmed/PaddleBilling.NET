using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionDiscountAddedAction>))]
public enum SubscriptionHistoryDetailSubscriptionDiscountAddedAction
{
    /// <summary>A discount was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_discount_added")]
    SubscriptionDiscountAdded,
}

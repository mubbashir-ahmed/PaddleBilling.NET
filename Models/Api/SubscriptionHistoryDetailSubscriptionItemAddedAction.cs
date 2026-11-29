using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionItemAddedAction>))]
public enum SubscriptionHistoryDetailSubscriptionItemAddedAction
{
    /// <summary>An item was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_item_added")]
    SubscriptionItemAdded,
}

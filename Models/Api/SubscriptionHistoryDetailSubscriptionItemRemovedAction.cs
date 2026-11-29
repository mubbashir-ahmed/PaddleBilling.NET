using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionItemRemovedAction>))]
public enum SubscriptionHistoryDetailSubscriptionItemRemovedAction
{
    /// <summary>An item was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_item_removed")]
    SubscriptionItemRemoved,
}

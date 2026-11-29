using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionItemQuantityUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionItemQuantityUpdatedAction
{
    /// <summary>The quantity of an item on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_item_quantity_updated")]
    SubscriptionItemQuantityUpdated,
}

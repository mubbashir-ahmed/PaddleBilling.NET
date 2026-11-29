using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionBusinessAddedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBusinessAddedAction
{
    /// <summary>A business was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_business_added")]
    SubscriptionBusinessAdded,
}

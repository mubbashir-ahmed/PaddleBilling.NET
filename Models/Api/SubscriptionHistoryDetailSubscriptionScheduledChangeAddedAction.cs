using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionScheduledChangeAddedAction>))]
public enum SubscriptionHistoryDetailSubscriptionScheduledChangeAddedAction
{
    /// <summary>A scheduled change was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_added")]
    SubscriptionScheduledChangeAdded,
}

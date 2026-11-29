using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionScheduledChangeRemovedAction>))]
public enum SubscriptionHistoryDetailSubscriptionScheduledChangeRemovedAction
{
    /// <summary>A scheduled change was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_removed")]
    SubscriptionScheduledChangeRemoved,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionScheduledChangeUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionScheduledChangeUpdatedAction
{
    /// <summary>A scheduled change on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_updated")]
    SubscriptionScheduledChangeUpdated,
}

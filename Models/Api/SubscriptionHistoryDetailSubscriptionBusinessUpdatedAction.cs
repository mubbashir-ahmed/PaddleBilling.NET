using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionBusinessUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBusinessUpdatedAction
{
    /// <summary>The business on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_business_updated")]
    SubscriptionBusinessUpdated,
}

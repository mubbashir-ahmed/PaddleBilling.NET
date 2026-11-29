using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionBusinessRemovedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBusinessRemovedAction
{
    /// <summary>The business was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_business_removed")]
    SubscriptionBusinessRemoved,
}

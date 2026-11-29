using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionCustomDataUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionCustomDataUpdatedAction
{
    /// <summary>The custom data on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_custom_data_updated")]
    SubscriptionCustomDataUpdated,
}

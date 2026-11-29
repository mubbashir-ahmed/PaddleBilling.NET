using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionAddressUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionAddressUpdatedAction
{
    /// <summary>The address on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_address_updated")]
    SubscriptionAddressUpdated,
}

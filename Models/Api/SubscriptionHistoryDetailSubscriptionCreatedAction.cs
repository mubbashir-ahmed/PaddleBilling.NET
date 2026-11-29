using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionCreatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionCreatedAction
{
    /// <summary>The subscription was created.</summary>
    [JsonStringEnumMemberName("subscription_created")]
    SubscriptionCreated,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionResumedAction>))]
public enum SubscriptionHistoryDetailSubscriptionResumedAction
{
    /// <summary>The subscription's status became active after being paused.</summary>
    [JsonStringEnumMemberName("subscription_resumed")]
    SubscriptionResumed,
}

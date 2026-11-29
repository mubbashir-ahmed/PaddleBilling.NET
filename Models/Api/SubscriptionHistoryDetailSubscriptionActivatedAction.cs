using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionActivatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionActivatedAction
{
    /// <summary>The subscription's status became active.</summary>
    [JsonStringEnumMemberName("subscription_activated")]
    SubscriptionActivated,
}

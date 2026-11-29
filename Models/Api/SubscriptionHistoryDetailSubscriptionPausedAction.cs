using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionPausedAction>))]
public enum SubscriptionHistoryDetailSubscriptionPausedAction
{
    /// <summary>The subscription's status became paused.</summary>
    [JsonStringEnumMemberName("subscription_paused")]
    SubscriptionPaused,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionCanceledAction>))]
public enum SubscriptionHistoryDetailSubscriptionCanceledAction
{
    /// <summary>The subscription's status became canceled.</summary>
    [JsonStringEnumMemberName("subscription_canceled")]
    SubscriptionCanceled,
}

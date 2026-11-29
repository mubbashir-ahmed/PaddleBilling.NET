using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionRenewedAction>))]
public enum SubscriptionHistoryDetailSubscriptionRenewedAction
{
    /// <summary>The subscription renewed for a new billing period.</summary>
    [JsonStringEnumMemberName("subscription_renewed")]
    SubscriptionRenewed,
}

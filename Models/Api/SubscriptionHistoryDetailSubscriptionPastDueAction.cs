using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionPastDueAction>))]
public enum SubscriptionHistoryDetailSubscriptionPastDueAction
{
    /// <summary>The subscription's status became past_due after a payment failed.</summary>
    [JsonStringEnumMemberName("subscription_past_due")]
    SubscriptionPastDue,
}

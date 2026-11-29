using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionPaymentAttemptedAction>))]
public enum SubscriptionHistoryDetailSubscriptionPaymentAttemptedAction
{
    /// <summary>A payment for a change to the subscription was attempted and failed.</summary>
    [JsonStringEnumMemberName("subscription_payment_attempted")]
    SubscriptionPaymentAttempted,
}

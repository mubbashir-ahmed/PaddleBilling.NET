using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionPaymentAttemptedAction>))]
public enum SubscriptionHistoryDetailSubscriptionPaymentAttemptedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A payment for a change to the subscription was attempted and failed.</summary>
    [JsonStringEnumMemberName("subscription_payment_attempted")]
    SubscriptionPaymentAttempted,
}

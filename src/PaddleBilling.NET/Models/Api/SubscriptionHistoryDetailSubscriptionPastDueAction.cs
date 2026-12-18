using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionPastDueAction>))]
public enum SubscriptionHistoryDetailSubscriptionPastDueAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The subscription's status became past_due after a payment failed.</summary>
    [JsonStringEnumMemberName("subscription_past_due")]
    SubscriptionPastDue,
}

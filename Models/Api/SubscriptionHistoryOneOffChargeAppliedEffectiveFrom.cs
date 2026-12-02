using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>When the customer was or will be billed for the one-off charge.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryOneOffChargeAppliedEffectiveFrom>))]
public enum SubscriptionHistoryOneOffChargeAppliedEffectiveFrom
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The one-off charge was billed at the time of this action — a transaction was created right away.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,

    /// <summary>The one-off charge was added to the transaction created when the subscription next renews. The customer will be billed for it as part of that renewal.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,
}

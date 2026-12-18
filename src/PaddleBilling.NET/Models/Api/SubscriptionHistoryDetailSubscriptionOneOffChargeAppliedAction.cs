using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionOneOffChargeAppliedAction>))]
public enum SubscriptionHistoryDetailSubscriptionOneOffChargeAppliedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A one-time charge was applied to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_one_off_charge_applied")]
    SubscriptionOneOffChargeApplied,
}

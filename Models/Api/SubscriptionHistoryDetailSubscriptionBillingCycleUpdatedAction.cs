using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionBillingCycleUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBillingCycleUpdatedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The billing cycle that sets how often the subscription renews was changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_cycle_updated")]
    SubscriptionBillingCycleUpdated,
}

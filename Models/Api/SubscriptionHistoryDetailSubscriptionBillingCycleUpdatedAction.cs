using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionBillingCycleUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBillingCycleUpdatedAction
{
    /// <summary>The billing cycle that sets how often the subscription renews was changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_cycle_updated")]
    SubscriptionBillingCycleUpdated,
}

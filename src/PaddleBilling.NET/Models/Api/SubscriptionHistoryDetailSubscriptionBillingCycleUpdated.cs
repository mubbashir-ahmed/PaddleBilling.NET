namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_billing_cycle_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionBillingCycleUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionBillingCycleUpdatedAction? Action { get; set; }

    /// <summary>Updated billing cycle of the subscription. This is what the billing cycle was changed to.</summary>
    public Duration? BillingCycle { get; set; }

    /// <summary>Billing period of the subscription after the billing cycle was updated.</summary>
    public TimePeriod? CurrentBillingPeriod { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? NextBilledAt { get; set; }
}

namespace PaddleBilling.NET.Models;

/// <summary>Resumes a paused subscription on a date.</summary>
public sealed class SubscriptionResumeOnDate : SubscriptionResume
{
    /// <summary>When this scheduled change should take effect from. RFC 3339 datetime string of when the subscription should resume. Valid where subscriptions are active with a scheduled change to pause, or where they have the status of paused.</summary>
    public required DateTimeOffset EffectiveFrom { get; set; }

    /// <summary>How Paddle should set the billing period for the subscription when resuming. If omitted, defaults to start_new_billing_period.</summary>
    public SubscriptionOnResume? OnResume { get; set; }
}

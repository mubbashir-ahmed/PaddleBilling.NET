namespace PaddleBilling.NET.Models;

/// <summary>Resumes a paused subscription immediately.</summary>
public sealed class SubscriptionResumeImmediately : SubscriptionResume
{
    /// <summary>When this subscription change should take effect from. You can pass immediately to resume immediately. Valid where subscriptions have the status of paused. Defaults to immediately if omitted.</summary>
    public EffectiveFromImmediately EffectiveFrom { get; set; } = EffectiveFromImmediately.Immediately;

    /// <summary>How Paddle should set the billing period for the subscription when resuming. If omitted, defaults to start_new_billing_period.</summary>
    public SubscriptionOnResume? OnResume { get; set; }
}

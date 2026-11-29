namespace PaddleBilling.NET.Models;

/// <summary>SubscriptionCancel.</summary>
public sealed class SubscriptionCancel
{
    /// <summary>When this subscription change should take effect from. Defaults to next_billing_period, which creates a scheduled_change to apply the subscription change at the end of the billing period.</summary>
    public EffectiveFrom? EffectiveFrom { get; set; }
}

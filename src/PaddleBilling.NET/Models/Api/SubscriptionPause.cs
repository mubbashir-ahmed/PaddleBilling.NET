namespace PaddleBilling.NET.Models;

/// <summary>Request body for <see cref="PaddleBilling.NET.Interfaces.Clients.ISubscriptionsClient.PauseAsync"/>.</summary>
public sealed class SubscriptionPause
{
    /// <summary>When this subscription change should take effect from. Defaults to next_billing_period, which creates a scheduled_change to apply the subscription change at the end of the billing period.</summary>
    public EffectiveFrom? EffectiveFrom { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? ResumeAt { get; set; }

    /// <summary>How Paddle should set the billing period for the subscription when resuming. If omitted, defaults to start_new_billing_period.</summary>
    public SubscriptionOnResume? OnResume { get; set; }
}

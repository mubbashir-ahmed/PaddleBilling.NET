namespace PaddleBilling.NET.Models;

/// <summary>Change that's scheduled to be applied to a subscription. Use the pause subscription, cancel subscription, and resume subscription operations to create scheduled changes. null if no scheduled changes.</summary>
public sealed class SubscriptionScheduledChange
{
    /// <summary>Kind of change that's scheduled to be applied to this subscription.</summary>
    public SubscriptionScheduledChangeAction? Action { get; set; }

    /// <summary>RFC 3339 datetime string of when this scheduled change takes effect.</summary>
    public DateTimeOffset? EffectiveAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? ResumeAt { get; set; }
}

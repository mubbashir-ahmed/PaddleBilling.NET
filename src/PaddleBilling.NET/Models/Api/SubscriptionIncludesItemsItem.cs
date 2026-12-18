namespace PaddleBilling.NET.Models;

/// <summary>Represents a subscription item.</summary>
public sealed class SubscriptionIncludesItemsItem
{
    /// <summary>Status of this subscription item. Set automatically by Paddle.</summary>
    public ItemSubscriptionStatus? Status { get; set; }

    /// <summary>Quantity of this item on the subscription.</summary>
    public decimal? Quantity { get; set; }

    /// <summary>Whether this is a recurring item. false if one-time.</summary>
    public bool? Recurring { get; set; }

    /// <summary>RFC 3339 datetime string of when this item was added to this subscription.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this item was last updated on this subscription.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? PreviouslyBilledAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? NextBilledAt { get; set; }

    /// <summary>Trial dates for this item.</summary>
    public TimePeriod? TrialDates { get; set; }

    /// <summary>Related price entity for this item. This reflects the price entity at the time it was added to the subscription.</summary>
    public Price? Price { get; set; }

    /// <summary>Related product entity for this item. This reflects the product entity at the time it was added to the subscription.</summary>
    public Product? Product { get; set; }
}

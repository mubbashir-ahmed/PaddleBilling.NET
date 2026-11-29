namespace PaddleBilling.NET.Models;

/// <summary>Preview of the next transaction for this subscription. May include prorated charges that aren't yet billed and one-time charges. null if the subscription is scheduled to cancel or pause.</summary>
public sealed class SubscriptionNextTransaction
{
    /// <summary>Billing period for the next transaction.</summary>
    public TimePeriod? BillingPeriod { get; set; }

    /// <summary>Calculated totals for a transaction preview, including discounts, tax, and currency conversion. Considered the source of truth for totals on a transaction preview.</summary>
    public TransactionPreviewDetails? Details { get; set; }

    /// <summary>Preview of adjustments for the next transaction.</summary>
    public IReadOnlyList<SubscriptionNextTransactionAdjustmentsItem>? Adjustments { get; set; }
}

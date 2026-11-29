namespace PaddleBilling.NET.Models;

/// <summary>How proration was calculated for this item. Populated when a transaction is created from a subscription change, where proration_billing_mode was prorated_immediately or prorated_next_billing_period. Set automatically by Paddle.</summary>
public sealed class TransactionItemProration
{
    /// <summary>Rate used to calculate proration.</summary>
    public string? Rate { get; set; }

    /// <summary>Billing period that proration is based on.</summary>
    public TimePeriod? BillingPeriod { get; set; }
}

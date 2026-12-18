namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_one_off_charge_applied actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionOneOffChargeApplied : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionOneOffChargeAppliedAction? Action { get; set; }

    /// <summary>When the customer was billed for the one-off charge.</summary>
    public SubscriptionHistoryOneOffChargeAppliedEffectiveFrom? EffectiveFrom { get; set; }

    /// <summary>Items that were charged as part of the one-off charge.</summary>
    public IReadOnlyList<SubscriptionHistoryDetailSubscriptionOneOffChargeAppliedItemsItem>? Items { get; set; }

    /// <summary>How Paddle handled payment failure for the one-off charge.</summary>
    public SubscriptionOnPaymentFailure? OnPaymentFailure { get; set; }

    /// <summary>Unique Paddle ID for this transaction entity, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }
}

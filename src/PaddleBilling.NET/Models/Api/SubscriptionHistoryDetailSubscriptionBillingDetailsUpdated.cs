namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_billing_details_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionBillingDetailsUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionBillingDetailsUpdatedAction? Action { get; set; }

    /// <summary>Updated billing details on the subscription. This is what the billing details were changed to.</summary>
    public BillingDetails? BillingDetails { get; set; }
}

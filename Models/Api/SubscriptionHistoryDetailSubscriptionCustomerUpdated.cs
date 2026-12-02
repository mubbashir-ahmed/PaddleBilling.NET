namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_customer_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionCustomerUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionCustomerUpdatedAction? Action { get; set; }

    /// <summary>Updated customer on the subscription. This is what the customer was changed to.</summary>
    public Customer? Customer { get; set; }
}

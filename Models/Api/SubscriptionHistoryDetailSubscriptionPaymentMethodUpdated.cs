namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_payment_method_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionPaymentMethodUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionPaymentMethodUpdatedAction? Action { get; set; }
}

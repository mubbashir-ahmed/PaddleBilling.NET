namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_payment_method_removed actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionPaymentMethodRemoved : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionPaymentMethodRemovedAction? Action { get; set; }
}

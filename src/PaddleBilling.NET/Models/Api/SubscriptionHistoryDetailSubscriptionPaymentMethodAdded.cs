namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_payment_method_added actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionPaymentMethodAdded : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionPaymentMethodAddedAction? Action { get; set; }
}

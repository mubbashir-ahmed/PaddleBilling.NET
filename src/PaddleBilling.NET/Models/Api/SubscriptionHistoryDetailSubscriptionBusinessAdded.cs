namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_business_added actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionBusinessAdded : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionBusinessAddedAction? Action { get; set; }

    /// <summary>New business on the subscription.</summary>
    public Business? Business { get; set; }
}

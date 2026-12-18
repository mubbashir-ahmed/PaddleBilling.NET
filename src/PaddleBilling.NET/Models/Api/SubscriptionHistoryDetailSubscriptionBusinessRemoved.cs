namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_business_removed actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionBusinessRemoved : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionBusinessRemovedAction? Action { get; set; }

    /// <summary>Business that was removed from the subscription.</summary>
    public Business? Business { get; set; }
}

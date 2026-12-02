namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_business_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionBusinessUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionBusinessUpdatedAction? Action { get; set; }

    /// <summary>Updated business on the subscription. This is what the business was changed to.</summary>
    public Business? Business { get; set; }
}

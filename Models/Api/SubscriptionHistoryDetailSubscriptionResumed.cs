namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_resumed actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionResumed : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionResumedAction? Action { get; set; }

    /// <summary>The status of the subscription after resuming.</summary>
    public StatusSubscription? Status { get; set; }

    /// <summary>How the subscription was resumed. Indicates whether a new billing period was started or the existing one continued.</summary>
    public SubscriptionOnResume? OnResume { get; set; }
}

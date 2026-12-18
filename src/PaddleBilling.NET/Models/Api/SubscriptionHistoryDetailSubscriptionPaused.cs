namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_paused actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionPaused : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionPausedAction? Action { get; set; }

    /// <summary>Whether the subscription was paused immediately, or scheduled to pause.</summary>
    public SubscriptionHistoryPausedEffectiveFrom? EffectiveFrom { get; set; }

    /// <summary>The status of the subscription after pausing.</summary>
    public StatusSubscription? Status { get; set; }
}

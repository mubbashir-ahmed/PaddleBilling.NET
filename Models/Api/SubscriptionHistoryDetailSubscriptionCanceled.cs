namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_canceled actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionCanceled : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionCanceledAction? Action { get; set; }

    /// <summary>When the subscription cancellation took effect.</summary>
    public SubscriptionHistoryCanceledEffectiveFrom? EffectiveFrom { get; set; }
}

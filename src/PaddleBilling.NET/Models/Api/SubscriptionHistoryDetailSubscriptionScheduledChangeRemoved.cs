namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_scheduled_change_removed actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionScheduledChangeRemoved : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionScheduledChangeRemovedAction? Action { get; set; }

    /// <summary>Details of the scheduled change that was removed from the subscription.</summary>
    public SubscriptionScheduledChange? ScheduledChange { get; set; }
}

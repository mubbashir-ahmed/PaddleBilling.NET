namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_scheduled_change_added actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionScheduledChangeAdded : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionScheduledChangeAddedAction? Action { get; set; }

    /// <summary>Details of the scheduled change that was added to the subscription.</summary>
    public SubscriptionScheduledChange? ScheduledChange { get; set; }
}

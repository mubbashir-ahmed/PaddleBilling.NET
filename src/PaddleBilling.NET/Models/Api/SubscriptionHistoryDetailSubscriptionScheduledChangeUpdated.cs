namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_scheduled_change_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionScheduledChangeUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionScheduledChangeUpdatedAction? Action { get; set; }

    /// <summary>Details of the updated scheduled change on the subscription. This is what the scheduled change was changed to.</summary>
    public SubscriptionScheduledChange? ScheduledChange { get; set; }
}

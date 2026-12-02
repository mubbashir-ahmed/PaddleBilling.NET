namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="CustomerPortalSessionUrls.Subscriptions"/>.</summary>
public sealed class CustomerPortalSessionUrlsSubscriptionsItem
{
    /// <summary>Paddle ID of the subscription that the authenticated customer portal deep links are for.</summary>
    public string? Id { get; set; }

    /// <summary>Link to the page for this subscription in the customer portal with the subscription cancellation form pre-opened. Use as part of cancel subscription workflows.</summary>
    public string? CancelSubscription { get; set; }

    /// <summary>Link to the page for this subscription in the customer portal with the payment method update form pre-opened. Use as part of workflows to let customers update their payment details. If a manually-collected subscription, opens the overview page for this subscription.</summary>
    public string? UpdateSubscriptionPaymentMethod { get; set; }

    /// <summary>Link to the page for this subscription in the customer portal, with no form pre-opened. Use to let customers manage the subscription themselves rather than sending them into one specific action.</summary>
    public string? ViewSubscription { get; set; }
}

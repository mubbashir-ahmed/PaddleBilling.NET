namespace PaddleBilling.NET.Models;

/// <summary>Customer portal deep links for this subscription. Authenticated links are only returned when your API key has Customer portal session (Write) permission. For security, the token appended to authenticated links is temporary. You shouldn't store them.</summary>
public sealed class SubscriptionManagementUrls
{
    /// <summary>Link to the page for this subscription in the customer portal with the payment method update form pre-opened. Use as part of workflows to let customers update their payment details. null for manually-collected subscriptions.</summary>
    public string? UpdatePaymentMethod { get; set; }

    /// <summary>Link to the page for this subscription in the customer portal with the subscription cancellation form pre-opened. Use as part of cancel subscription workflows.</summary>
    public string? Cancel { get; set; }

    /// <summary>Link to the page for this subscription in the customer portal, with no form pre-opened. Use to let customers manage the subscription themselves rather than sending them into one specific action.</summary>
    public string? ViewSubscription { get; set; }
}

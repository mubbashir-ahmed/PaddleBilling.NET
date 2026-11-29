namespace PaddleBilling.NET.Models;

/// <summary>Authenticated customer portal deep links. For security, the token appended to each link is temporary. You shouldn't store these links.</summary>
public sealed class CustomerPortalSessionUrls
{
    /// <summary>Authenticated customer portal deep links that aren't associated with a specific entity.</summary>
    public CustomerPortalSessionUrlsGeneral? General { get; set; }

    /// <summary>List of generated authenticated customer portal deep links for the subscriptions passed in the subscription_ids array in the request. If subscriptions are paused or canceled, links open the overview page for a subscription. Empty if no subscriptions passed in the request.</summary>
    public IReadOnlyList<CustomerPortalSessionUrlsSubscriptionsItem2>? Subscriptions { get; set; }
}

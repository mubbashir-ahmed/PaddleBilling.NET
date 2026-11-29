using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of history entries for a subscription. Use the query parameters to filter and page through results. Subscription history records the changes made to a subscription over its lifetime, so you can see what changed, when it happened, where it originated, and who made the change. Each change is a separate history entry, and some entries also include a reason. Paddle began recording subscription history on June 29, 2026. For subscriptions that existed before then, Paddle auto…</summary>
public interface ISubscriptionHistoryClient : IApiClient
{
    /// <summary>List history for a subscription. <c>GET /subscriptions/{subscription_id}/history</c>.</summary>
    /// <param name="subscriptionId">subscription_id.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<SubscriptionHistory>> ListAsync(string subscriptionId, ListSubscriptionHistoryQuery? query = null, CancellationToken cancellationToken = default);
}

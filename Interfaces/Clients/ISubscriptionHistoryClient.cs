using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing subscription history endpoints. Each method names the operation and path it sends.</summary>
public interface ISubscriptionHistoryClient : IApiClient
{
    /// <summary>List history for a subscription. <c>GET /subscriptions/{subscription_id}/history</c>.</summary>
    /// <param name="subscriptionId">subscription_id.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingListResponse<SubscriptionHistory>> ListAsync(string subscriptionId, ListSubscriptionHistoryQuery? query = null, CancellationToken cancellationToken = default);
}

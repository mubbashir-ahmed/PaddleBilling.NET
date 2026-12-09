using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing customer portals endpoints. Each method names the operation and path it sends.</summary>
public interface ICustomerPortalsClient : IApiClient
{
    /// <summary>Create a customer portal session. <c>POST /customers/{customer_id}/portal-sessions</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<CustomerPortalSession>> CreateSessionAsync(string customerId, CustomerPortalSessionCreate body, CancellationToken cancellationToken = default);
}

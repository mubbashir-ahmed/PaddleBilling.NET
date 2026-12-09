using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing businesses endpoints. Each method names the operation and path it sends.</summary>
public interface IBusinessesClient : IApiClient
{
    /// <summary>List businesses for a customer. <c>GET /customers/{customer_id}/businesses</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingListResponse<Business>> ListAsync(string customerId, ListBusinessesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a business for a customer. <c>POST /customers/{customer_id}/businesses</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Business>> CreateAsync(string customerId, BusinessCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a business for a customer. <c>GET /customers/{customer_id}/businesses/{business_id}</c>.</summary>
    /// <param name="businessId">Paddle ID of the business entity to work with.</param>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="businessId"/> or <paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="businessId"/> or <paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Business>> GetAsync(string businessId, string customerId, CancellationToken cancellationToken = default);

    /// <summary>Update a business for a customer. <c>PATCH /customers/{customer_id}/businesses/{business_id}</c>.</summary>
    /// <param name="businessId">Paddle ID of the business entity to work with.</param>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="businessId"/> or <paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="businessId"/> or <paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Business>> UpdateAsync(string businessId, string customerId, BusinessUpdate body, CancellationToken cancellationToken = default);
}

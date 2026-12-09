using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing addresses endpoints. Each method names the operation and path it sends.</summary>
public interface IAddressesClient : IApiClient
{
    /// <summary>List addresses for a customer. <c>GET /customers/{customer_id}/addresses</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingListResponse<Address>> ListAsync(string customerId, ListAddressesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create an address for a customer. <c>POST /customers/{customer_id}/addresses</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Address>> CreateAsync(string customerId, AddressCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get an address for a customer. <c>GET /customers/{customer_id}/addresses/{address_id}</c>.</summary>
    /// <param name="addressId">Paddle ID of the address entity to work with.</param>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="addressId"/> or <paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="addressId"/> or <paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Address>> GetAsync(string addressId, string customerId, CancellationToken cancellationToken = default);

    /// <summary>Update an address for a customer. <c>PATCH /customers/{customer_id}/addresses/{address_id}</c>.</summary>
    /// <param name="addressId">Paddle ID of the address entity to work with.</param>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="addressId"/> or <paramref name="customerId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="addressId"/> or <paramref name="customerId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Address>> UpdateAsync(string addressId, string customerId, AddressUpdate body, CancellationToken cancellationToken = default);
}

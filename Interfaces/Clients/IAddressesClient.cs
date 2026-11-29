using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of addresses for a customer. Use the query parameters to page through results. By default, Paddle returns addresses that are active. Use the status query parameter to return addresses that are archived.</summary>
public interface IAddressesClient : IApiClient
{
    /// <summary>List addresses for a customer. <c>GET /customers/{customer_id}/addresses</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Address>> ListAsync(string customerId, ListAddressesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create an address for a customer. <c>POST /customers/{customer_id}/addresses</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Address>> CreateAsync(string customerId, AddressCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get an address for a customer. <c>GET /customers/{customer_id}/addresses/{address_id}</c>.</summary>
    /// <param name="addressId">Paddle ID of the address entity to work with..</param>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Address>> GetAsync(string addressId, string customerId, CancellationToken cancellationToken = default);

    /// <summary>Update an address for a customer. <c>PATCH /customers/{customer_id}/addresses/{address_id}</c>.</summary>
    /// <param name="addressId">Paddle ID of the address entity to work with..</param>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Address>> UpdateAsync(string addressId, string customerId, AddressUpdate body, CancellationToken cancellationToken = default);
}

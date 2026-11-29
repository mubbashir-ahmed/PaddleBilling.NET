using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of customers. Use the query parameters to page through results. By default, Paddle returns customers that are active. Use the status query parameter to return customers that are archived.</summary>
public interface ICustomersClient : IApiClient
{
    /// <summary>List customers. <c>GET /customers</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Customer>> ListAsync(ListCustomersQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a customer. <c>POST /customers</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Customer>> CreateAsync(CustomerCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a customer. <c>GET /customers/{customer_id}</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CustomerIncludes>> GetAsync(string customerId, CancellationToken cancellationToken = default);

    /// <summary>Update a customer. <c>PATCH /customers/{customer_id}</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Customer>> UpdateAsync(string customerId, CustomerUpdate body, CancellationToken cancellationToken = default);

    /// <summary>List credit balances for a customer. <c>GET /customers/{customer_id}/credit-balances</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<CreditBalance>> ListCreditBalancesAsync(string customerId, ListCreditBalancesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Generate an authentication token for a customer. <c>POST /customers/{customer_id}/auth-token</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CustomerAuthenticationToken>> GenerateAuthenticationTokenAsync(string customerId, CancellationToken cancellationToken = default);
}

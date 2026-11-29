using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ICustomersClient"/>
public sealed class CustomersClient : ApiClientBase, ICustomersClient
{
    /// <summary>Initializes a new instance of the <see cref="CustomersClient"/> class.</summary>
    public CustomersClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<Customer>> ListAsync(ListCustomersQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListCustomers;
        return GetListAsync<Customer>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Customer>> CreateAsync(CustomerCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateCustomer;
        return PostAsync<Customer>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CustomerIncludes>> GetAsync(string customerId, CancellationToken cancellationToken = default)
    {
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));

        var path = ApiEndpoints.GetCustomer;
        path = path.Replace("{customer_id}", Uri.EscapeDataString(customerId));

        return GetAsync<CustomerIncludes>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Customer>> UpdateAsync(string customerId, CustomerUpdate body, CancellationToken cancellationToken = default)
    {
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateCustomer;
        path = path.Replace("{customer_id}", Uri.EscapeDataString(customerId));

        return PatchAsync<Customer>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<CreditBalance>> ListCreditBalancesAsync(string customerId, ListCreditBalancesQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));

        var path = ApiEndpoints.ListCreditBalances;
        path = path.Replace("{customer_id}", Uri.EscapeDataString(customerId));

        return GetListAsync<CreditBalance>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CustomerAuthenticationToken>> GenerateAuthenticationTokenAsync(string customerId, CancellationToken cancellationToken = default)
    {
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));

        var path = ApiEndpoints.GenerateCustomerAuthenticationToken;
        path = path.Replace("{customer_id}", Uri.EscapeDataString(customerId));

        return PostAsync<CustomerAuthenticationToken>(path, null, null, cancellationToken);
    }
}

using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IAddressesClient"/>
public sealed class AddressesClient : ApiClientBase, IAddressesClient
{
    /// <summary>Initializes a new instance of the <see cref="AddressesClient"/> class.</summary>
    public AddressesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<Address>> ListAsync(string customerId, ListAddressesQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListAddresses;
        path = path.Replace("{customer_id}", EscapePathSegment(customerId, nameof(customerId)));

        return GetListAsync<Address>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Address>> CreateAsync(string customerId, AddressCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateAddress;
        path = path.Replace("{customer_id}", EscapePathSegment(customerId, nameof(customerId)));

        return PostAsync<Address>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Address>> GetAsync(string addressId, string customerId, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetAddress;
        path = path.Replace("{address_id}", EscapePathSegment(addressId, nameof(addressId)));
        path = path.Replace("{customer_id}", EscapePathSegment(customerId, nameof(customerId)));

        return GetAsync<Address>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Address>> UpdateAsync(string addressId, string customerId, AddressUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateAddress;
        path = path.Replace("{address_id}", EscapePathSegment(addressId, nameof(addressId)));
        path = path.Replace("{customer_id}", EscapePathSegment(customerId, nameof(customerId)));

        return PatchAsync<Address>(path, body, null, cancellationToken);
    }
}

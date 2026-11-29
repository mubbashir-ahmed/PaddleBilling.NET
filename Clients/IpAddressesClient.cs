using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IIpAddressesClient"/>
public sealed class IpAddressesClient : ApiClientBase, IIpAddressesClient
{
    /// <summary>Initializes a new instance of the <see cref="IpAddressesClient"/> class.</summary>
    public IpAddressesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<IpAddressResponseData>> GetAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetIpAddresses;
        return GetAsync<IpAddressResponseData>(path, null, cancellationToken);
    }
}

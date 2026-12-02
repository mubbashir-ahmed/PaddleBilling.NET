using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing IP addresses endpoints. Each method names the operation and path it sends.</summary>
public interface IIpAddressesClient : IApiClient
{
    /// <summary>Get Paddle IP addresses. <c>GET /ips</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<IpAddressResponseData>> GetAsync(CancellationToken cancellationToken = default);
}

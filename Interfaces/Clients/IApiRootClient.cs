using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing API root endpoints. Each method names the operation and path it sends.</summary>
public interface IApiRootClient : IApiClient
{
    /// <summary>Get API root. <c>GET /</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<RootContext>> GetAsync(CancellationToken cancellationToken = default);
}

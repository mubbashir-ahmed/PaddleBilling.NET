using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing simulation types endpoints. Each method names the operation and path it sends.</summary>
public interface ISimulationTypesClient : IApiClient
{
    /// <summary>List simulation types. <c>GET /simulation-types</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<SimulationType>> ListAsync(CancellationToken cancellationToken = default);
}

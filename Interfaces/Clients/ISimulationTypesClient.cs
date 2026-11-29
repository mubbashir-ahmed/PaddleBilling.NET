using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a list of simulation types (events and scenarios) that you can choose from when creating simulations.</summary>
public interface ISimulationTypesClient : IApiClient
{
    /// <summary>List simulation types. <c>GET /simulation-types</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<SimulationType>> ListAsync(CancellationToken cancellationToken = default);
}

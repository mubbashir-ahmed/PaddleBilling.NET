using System.Text.Json;
using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of simulation runs. Use the query parameters to page through results. Use the include parameter to include related entities in the response.</summary>
public interface ISimulationRunsClient : IApiClient
{
    /// <summary>List runs for a simulation. <c>GET /simulations/{simulation_id}/runs</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with..</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<JsonElement>> ListAsync(string simulationId, ListSimulationRunsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a run for a simulation. <c>POST /simulations/{simulation_id}/runs</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> CreateAsync(string simulationId, CancellationToken cancellationToken = default);

    /// <summary>Get a run for a simulation. <c>GET /simulations/{simulation_id}/runs/{simulation_run_id}</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with..</param>
    /// <param name="simulationRunId">Paddle ID of the simulation run entity to work with..</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> GetAsync(string simulationId, string simulationRunId, GetSimulationRunQuery? query = null, CancellationToken cancellationToken = default);
}

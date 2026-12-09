using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing simulation runs endpoints. Each method names the operation and path it sends.</summary>
public interface ISimulationRunsClient : IApiClient
{
    /// <summary>List runs for a simulation. <c>GET /simulations/{simulation_id}/runs</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="simulationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="simulationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingListResponse<SimulationRun>> ListAsync(string simulationId, ListSimulationRunsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a run for a simulation. <c>POST /simulations/{simulation_id}/runs</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="simulationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="simulationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<SimulationRun>> CreateAsync(string simulationId, CancellationToken cancellationToken = default);

    /// <summary>Get a run for a simulation. <c>GET /simulations/{simulation_id}/runs/{simulation_run_id}</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with.</param>
    /// <param name="simulationRunId">Paddle ID of the simulation run entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="simulationId"/> or <paramref name="simulationRunId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="simulationId"/> or <paramref name="simulationRunId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<SimulationRun>> GetAsync(string simulationId, string simulationRunId, GetSimulationRunQuery? query = null, CancellationToken cancellationToken = default);
}

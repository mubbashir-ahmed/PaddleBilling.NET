using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing simulation run events endpoints. Each method names the operation and path it sends.</summary>
public interface ISimulationRunEventsClient : IApiClient
{
    /// <summary>List events for a simulation run. <c>GET /simulations/{simulation_id}/runs/{simulation_run_id}/events</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with.</param>
    /// <param name="simulationRunId">Paddle ID of the simulation run entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<SimulationEvent>> ListAsync(string simulationId, string simulationRunId, ListSimulationsEventsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get an event for a simulation run. <c>GET /simulations/{simulation_id}/runs/{simulation_run_id}/events/{simulation_event_id}</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with.</param>
    /// <param name="simulationRunId">Paddle ID of the simulation run entity to work with.</param>
    /// <param name="simulationEventId">Paddle ID of the simulation event entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<SimulationEvent>> GetAsync(string simulationId, string simulationRunId, string simulationEventId, CancellationToken cancellationToken = default);

    /// <summary>Replay an event for a simulation run. <c>POST /simulations/{simulation_id}/runs/{simulation_run_id}/events/{simulation_event_id}/replay</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with.</param>
    /// <param name="simulationRunId">Paddle ID of the simulation run entity to work with.</param>
    /// <param name="simulationEventId">Paddle ID of the simulation event entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<SimulationEvent>> ReplayAsync(string simulationId, string simulationRunId, string simulationEventId, CancellationToken cancellationToken = default);
}

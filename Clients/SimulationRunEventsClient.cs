using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ISimulationRunEventsClient"/>
public sealed class SimulationRunEventsClient : ApiClientBase, ISimulationRunEventsClient
{
    /// <summary>Initializes a new instance of the <see cref="SimulationRunEventsClient"/> class.</summary>
    public SimulationRunEventsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<SimulationEvent>> ListAsync(string simulationId, string simulationRunId, ListSimulationsEventsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListSimulationsEvents;
        path = path.Replace("{simulation_id}", EscapePathSegment(simulationId, nameof(simulationId)));
        path = path.Replace("{simulation_run_id}", EscapePathSegment(simulationRunId, nameof(simulationRunId)));

        return GetListAsync<SimulationEvent>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SimulationEvent>> GetAsync(string simulationId, string simulationRunId, string simulationEventId, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetSimulationEvent;
        path = path.Replace("{simulation_id}", EscapePathSegment(simulationId, nameof(simulationId)));
        path = path.Replace("{simulation_run_id}", EscapePathSegment(simulationRunId, nameof(simulationRunId)));
        path = path.Replace("{simulation_event_id}", EscapePathSegment(simulationEventId, nameof(simulationEventId)));

        return GetAsync<SimulationEvent>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SimulationEvent>> ReplayAsync(string simulationId, string simulationRunId, string simulationEventId, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ReplaySimulationRunEvent;
        path = path.Replace("{simulation_id}", EscapePathSegment(simulationId, nameof(simulationId)));
        path = path.Replace("{simulation_run_id}", EscapePathSegment(simulationRunId, nameof(simulationRunId)));
        path = path.Replace("{simulation_event_id}", EscapePathSegment(simulationEventId, nameof(simulationEventId)));

        return PostAsync<SimulationEvent>(path, null, null, cancellationToken);
    }
}

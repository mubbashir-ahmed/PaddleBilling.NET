using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ISimulationRunsClient"/>
public sealed class SimulationRunsClient : ApiClientBase, ISimulationRunsClient
{
    /// <summary>Initializes a new instance of the <see cref="SimulationRunsClient"/> class.</summary>
    public SimulationRunsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<SimulationRun>> ListAsync(string simulationId, ListSimulationRunsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListSimulationRuns;
        path = path.Replace("{simulation_id}", EscapePathSegment(simulationId, nameof(simulationId)));

        return GetListAsync<SimulationRun>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SimulationRun>> CreateAsync(string simulationId, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.CreateSimulationRun;
        path = path.Replace("{simulation_id}", EscapePathSegment(simulationId, nameof(simulationId)));

        return PostAsync<SimulationRun>(path, null, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SimulationRun>> GetAsync(string simulationId, string simulationRunId, GetSimulationRunQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetSimulationRun;
        path = path.Replace("{simulation_id}", EscapePathSegment(simulationId, nameof(simulationId)));
        path = path.Replace("{simulation_run_id}", EscapePathSegment(simulationRunId, nameof(simulationRunId)));

        return GetAsync<SimulationRun>(path, query, cancellationToken);
    }
}

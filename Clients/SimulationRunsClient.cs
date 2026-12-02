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
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));

        var path = ApiEndpoints.ListSimulationRuns;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));

        return GetListAsync<SimulationRun>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SimulationRun>> CreateAsync(string simulationId, CancellationToken cancellationToken = default)
    {
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));

        var path = ApiEndpoints.CreateSimulationRun;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));

        return PostAsync<SimulationRun>(path, null, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SimulationRun>> GetAsync(string simulationId, string simulationRunId, GetSimulationRunQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));
        if (simulationRunId is null) throw new ArgumentNullException(nameof(simulationRunId));

        var path = ApiEndpoints.GetSimulationRun;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));
        path = path.Replace("{simulation_run_id}", Uri.EscapeDataString(simulationRunId));

        return GetAsync<SimulationRun>(path, query, cancellationToken);
    }
}

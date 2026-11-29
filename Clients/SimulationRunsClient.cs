using System.Text.Json;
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
    public Task<PaddleBillingListResponse<JsonElement>> ListAsync(string simulationId, ListSimulationRunsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));

        var path = ApiEndpoints.ListSimulationRuns;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));

        return GetListAsync<JsonElement>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<JsonElement>> CreateAsync(string simulationId, CancellationToken cancellationToken = default)
    {
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));

        var path = ApiEndpoints.CreateSimulationRun;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));

        return PostAsync<JsonElement>(path, null, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<JsonElement>> GetAsync(string simulationId, string simulationRunId, GetSimulationRunQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));
        if (simulationRunId is null) throw new ArgumentNullException(nameof(simulationRunId));

        var path = ApiEndpoints.GetSimulationRun;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));
        path = path.Replace("{simulation_run_id}", Uri.EscapeDataString(simulationRunId));

        return GetAsync<JsonElement>(path, query, cancellationToken);
    }
}

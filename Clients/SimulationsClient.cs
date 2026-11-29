using System.Text.Json;
using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ISimulationsClient"/>
public sealed class SimulationsClient : ApiClientBase, ISimulationsClient
{
    /// <summary>Initializes a new instance of the <see cref="SimulationsClient"/> class.</summary>
    public SimulationsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<JsonElement>> ListAsync(ListSimulationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListSimulations;
        return GetListAsync<JsonElement>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<JsonElement>> CreateAsync(JsonElement body, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.CreateSimulation;
        return PostAsync<JsonElement>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<JsonElement>> GetAsync(string simulationId, CancellationToken cancellationToken = default)
    {
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));

        var path = ApiEndpoints.GetSimulation;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));

        return GetAsync<JsonElement>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<JsonElement>> UpdateAsync(string simulationId, JsonElement body, CancellationToken cancellationToken = default)
    {
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));
        var path = ApiEndpoints.UpdateSimulation;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));

        return PatchAsync<JsonElement>(path, body, null, cancellationToken);
    }
}

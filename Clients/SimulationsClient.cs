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
    public Task<PaddleBillingListResponse<Simulation>> ListAsync(ListSimulationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListSimulations;
        return GetListAsync<Simulation>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Simulation>> CreateAsync(SimulationCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateSimulation;
        return PostAsync<Simulation>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Simulation>> GetAsync(string simulationId, CancellationToken cancellationToken = default)
    {
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));

        var path = ApiEndpoints.GetSimulation;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));

        return GetAsync<Simulation>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Simulation>> UpdateAsync(string simulationId, SimulationUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));
        var path = ApiEndpoints.UpdateSimulation;
        path = path.Replace("{simulation_id}", Uri.EscapeDataString(simulationId));

        return PatchAsync<Simulation>(path, body, null, cancellationToken);
    }
}

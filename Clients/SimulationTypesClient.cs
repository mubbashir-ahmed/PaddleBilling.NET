using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ISimulationTypesClient"/>
public sealed class SimulationTypesClient : ApiClientBase, ISimulationTypesClient
{
    /// <summary>Initializes a new instance of the <see cref="SimulationTypesClient"/> class.</summary>
    public SimulationTypesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<SimulationType>> ListAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListSimulationTypes;
        return GetListAsync<SimulationType>(path, null, cancellationToken);
    }
}

using System.Text.Json;
using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of simulations. Use the query parameters to page through results.</summary>
public interface ISimulationsClient : IApiClient
{
    /// <summary>List simulations. <c>GET /simulations</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<JsonElement>> ListAsync(ListSimulationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a simulation. <c>POST /simulations</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> CreateAsync(JsonElement body, CancellationToken cancellationToken = default);

    /// <summary>Get a simulation. <c>GET /simulations/{simulation_id}</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> GetAsync(string simulationId, CancellationToken cancellationToken = default);

    /// <summary>Update a simulation. <c>PATCH /simulations/{simulation_id}</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with..</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> UpdateAsync(string simulationId, JsonElement body, CancellationToken cancellationToken = default);
}

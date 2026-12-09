using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing simulations endpoints. Each method names the operation and path it sends.</summary>
public interface ISimulationsClient : IApiClient
{
    /// <summary>List simulations. <c>GET /simulations</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Simulation>> ListAsync(ListSimulationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a simulation. <c>POST /simulations</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Simulation>> CreateAsync(SimulationCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a simulation. <c>GET /simulations/{simulation_id}</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="simulationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="simulationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Simulation>> GetAsync(string simulationId, CancellationToken cancellationToken = default);

    /// <summary>Update a simulation. <c>PATCH /simulations/{simulation_id}</c>.</summary>
    /// <param name="simulationId">Paddle ID of the simulation entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="simulationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="simulationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Simulation>> UpdateAsync(string simulationId, SimulationUpdate body, CancellationToken cancellationToken = default);
}

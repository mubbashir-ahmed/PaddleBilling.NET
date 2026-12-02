using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing event types endpoints. Each method names the operation and path it sends.</summary>
public interface IEventTypesClient : IApiClient
{
    /// <summary>List events types. <c>GET /event-types</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<EventType>> ListAsync(CancellationToken cancellationToken = default);
}

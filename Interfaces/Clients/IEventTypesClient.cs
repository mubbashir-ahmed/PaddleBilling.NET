using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a list of event types. The response is not paginated.</summary>
public interface IEventTypesClient : IApiClient
{
    /// <summary>List events types. <c>GET /event-types</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<EventType>> ListAsync(CancellationToken cancellationToken = default);
}

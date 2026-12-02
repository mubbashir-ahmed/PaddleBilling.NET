using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing events endpoints. Each method names the operation and path it sends.</summary>
public interface IEventsClient : IApiClient
{
    /// <summary>List events. <c>GET /events</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<PaddleEvent>> ListAsync(ListEventsQuery? query = null, CancellationToken cancellationToken = default);
}

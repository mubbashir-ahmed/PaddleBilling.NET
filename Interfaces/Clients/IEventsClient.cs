using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of events that have occurred in the last 90 days. Use the query parameters to page through results. Events older than 90 days aren't retained. This is sometimes referred to as 'the event stream.'</summary>
public interface IEventsClient : IApiClient
{
    /// <summary>List events. <c>GET /events</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<PaddleEvent>> ListAsync(ListEventsQuery? query = null, CancellationToken cancellationToken = default);
}

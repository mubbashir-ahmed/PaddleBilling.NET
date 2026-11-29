using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IEventsClient"/>
public sealed class EventsClient : ApiClientBase, IEventsClient
{
    /// <summary>Initializes a new instance of the <see cref="EventsClient"/> class.</summary>
    public EventsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<PaddleEvent>> ListAsync(ListEventsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListEvents;
        return GetListAsync<PaddleEvent>(path, query, cancellationToken);
    }
}

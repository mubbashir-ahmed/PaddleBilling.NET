using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IEventTypesClient"/>
public sealed class EventTypesClient : ApiClientBase, IEventTypesClient
{
    /// <summary>Initializes a new instance of the <see cref="EventTypesClient"/> class.</summary>
    public EventTypesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<EventType>> ListAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListEventTypes;
        return GetListAsync<EventType>(path, null, cancellationToken);
    }
}

using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ISubscriptionHistoryClient"/>
public sealed class SubscriptionHistoryClient : ApiClientBase, ISubscriptionHistoryClient
{
    /// <summary>Initializes a new instance of the <see cref="SubscriptionHistoryClient"/> class.</summary>
    public SubscriptionHistoryClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<SubscriptionHistory>> ListAsync(string subscriptionId, ListSubscriptionHistoryQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));

        var path = ApiEndpoints.ListSubscriptionHistory;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return GetListAsync<SubscriptionHistory>(path, query, cancellationToken);
    }
}

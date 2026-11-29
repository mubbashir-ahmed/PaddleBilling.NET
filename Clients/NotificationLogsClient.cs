using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="INotificationLogsClient"/>
public sealed class NotificationLogsClient : ApiClientBase, INotificationLogsClient
{
    /// <summary>Initializes a new instance of the <see cref="NotificationLogsClient"/> class.</summary>
    public NotificationLogsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<NotificationLog>> ListAsync(string notificationId, ListNotificationLogsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (notificationId is null) throw new ArgumentNullException(nameof(notificationId));

        var path = ApiEndpoints.ListNotificationLogs;
        path = path.Replace("{notification_id}", Uri.EscapeDataString(notificationId));

        return GetListAsync<NotificationLog>(path, query, cancellationToken);
    }
}

using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="INotificationsClient"/>
public sealed class NotificationsClient : ApiClientBase, INotificationsClient
{
    /// <summary>Initializes a new instance of the <see cref="NotificationsClient"/> class.</summary>
    public NotificationsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<Notification>> ListAsync(ListNotificationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListNotifications;
        return GetListAsync<Notification>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Notification>> GetAsync(string notificationId, CancellationToken cancellationToken = default)
    {
        if (notificationId is null) throw new ArgumentNullException(nameof(notificationId));

        var path = ApiEndpoints.GetNotification;
        path = path.Replace("{notification_id}", Uri.EscapeDataString(notificationId));

        return GetAsync<Notification>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<NotificationReplay>> ReplayAsync(string notificationId, CancellationToken cancellationToken = default)
    {
        if (notificationId is null) throw new ArgumentNullException(nameof(notificationId));

        var path = ApiEndpoints.ReplayNotification;
        path = path.Replace("{notification_id}", Uri.EscapeDataString(notificationId));

        return PostAsync<NotificationReplay>(path, null, null, cancellationToken);
    }
}

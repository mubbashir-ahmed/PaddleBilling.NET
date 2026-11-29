using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of notification logs for a notification. A log includes information about delivery attempts, including failures. Notifications older than 90 days aren't retained. If you try to list logs for a notification that's no longer retained, Paddle returns an error.</summary>
public interface INotificationLogsClient : IApiClient
{
    /// <summary>List logs for a notification. <c>GET /notifications/{notification_id}/logs</c>.</summary>
    /// <param name="notificationId">Paddle ID of the notification entity to work with..</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<NotificationLog>> ListAsync(string notificationId, ListNotificationLogsQuery? query = null, CancellationToken cancellationToken = default);
}

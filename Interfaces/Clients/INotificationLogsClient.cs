using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing notification logs endpoints. Each method names the operation and path it sends.</summary>
public interface INotificationLogsClient : IApiClient
{
    /// <summary>List logs for a notification. <c>GET /notifications/{notification_id}/logs</c>.</summary>
    /// <param name="notificationId">Paddle ID of the notification entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="notificationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="notificationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingListResponse<NotificationLog>> ListAsync(string notificationId, ListNotificationLogsQuery? query = null, CancellationToken cancellationToken = default);
}

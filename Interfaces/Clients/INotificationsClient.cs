using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of notifications created in the last 90 days. Use the query parameters to page through results. Notifications older than 90 days aren't retained.</summary>
public interface INotificationsClient : IApiClient
{
    /// <summary>List notifications. <c>GET /notifications</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Notification>> ListAsync(ListNotificationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a notification. <c>GET /notifications/{notification_id}</c>.</summary>
    /// <param name="notificationId">Paddle ID of the notification entity to work with..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Notification>> GetAsync(string notificationId, CancellationToken cancellationToken = default);

    /// <summary>Replay a notification. <c>POST /notifications/{notification_id}/replay</c>.</summary>
    /// <param name="notificationId">Paddle ID of the notification entity to work with..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<NotificationReplay>> ReplayAsync(string notificationId, CancellationToken cancellationToken = default);
}

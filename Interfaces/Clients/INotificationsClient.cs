using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing notifications endpoints. Each method names the operation and path it sends.</summary>
public interface INotificationsClient : IApiClient
{
    /// <summary>List notifications. <c>GET /notifications</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Notification>> ListAsync(ListNotificationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a notification. <c>GET /notifications/{notification_id}</c>.</summary>
    /// <param name="notificationId">Paddle ID of the notification entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="notificationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="notificationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Notification>> GetAsync(string notificationId, CancellationToken cancellationToken = default);

    /// <summary>Replay a notification. <c>POST /notifications/{notification_id}/replay</c>.</summary>
    /// <param name="notificationId">Paddle ID of the notification entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="notificationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="notificationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<NotificationReplay>> ReplayAsync(string notificationId, CancellationToken cancellationToken = default);
}

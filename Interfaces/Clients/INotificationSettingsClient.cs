using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing notification settings endpoints. Each method names the operation and path it sends.</summary>
public interface INotificationSettingsClient : IApiClient
{
    /// <summary>List notification settings. <c>GET /notification-settings</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<NotificationSetting>> ListAsync(ListNotificationSettingsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a notification setting. <c>POST /notification-settings</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<NotificationSetting>> CreateAsync(NotificationSettingCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a notification setting. <c>GET /notification-settings/{notification_setting_id}</c>.</summary>
    /// <param name="notificationSettingId">Paddle ID of the notification setting entity (notification destination) to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="notificationSettingId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="notificationSettingId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<NotificationSetting>> GetAsync(string notificationSettingId, CancellationToken cancellationToken = default);

    /// <summary>Update a notification setting. <c>PATCH /notification-settings/{notification_setting_id}</c>.</summary>
    /// <param name="notificationSettingId">Paddle ID of the notification setting entity (notification destination) to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="notificationSettingId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="notificationSettingId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<NotificationSetting>> UpdateAsync(string notificationSettingId, NotificationSettingUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Delete a notification setting. <c>DELETE /notification-settings/{notification_setting_id}</c>.</summary>
    /// <param name="notificationSettingId">Paddle ID of the notification setting entity (notification destination) to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="notificationSettingId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="notificationSettingId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task DeleteAsync(string notificationSettingId, CancellationToken cancellationToken = default);
}

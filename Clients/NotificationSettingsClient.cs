using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="INotificationSettingsClient"/>
public sealed class NotificationSettingsClient : ApiClientBase, INotificationSettingsClient
{
    /// <summary>Initializes a new instance of the <see cref="NotificationSettingsClient"/> class.</summary>
    public NotificationSettingsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<NotificationSetting>> ListAsync(ListNotificationSettingsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListNotificationSettings;
        return GetListAsync<NotificationSetting>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<NotificationSetting>> CreateAsync(NotificationSettingCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateNotificationSetting;
        return PostAsync<NotificationSetting>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<NotificationSetting>> GetAsync(string notificationSettingId, CancellationToken cancellationToken = default)
    {
        if (notificationSettingId is null) throw new ArgumentNullException(nameof(notificationSettingId));

        var path = ApiEndpoints.GetNotificationSetting;
        path = path.Replace("{notification_setting_id}", Uri.EscapeDataString(notificationSettingId));

        return GetAsync<NotificationSetting>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<NotificationSetting>> UpdateAsync(string notificationSettingId, NotificationSettingUpdate body, CancellationToken cancellationToken = default)
    {
        if (notificationSettingId is null) throw new ArgumentNullException(nameof(notificationSettingId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateNotificationSetting;
        path = path.Replace("{notification_setting_id}", Uri.EscapeDataString(notificationSettingId));

        return PatchAsync<NotificationSetting>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task DeleteAsync(string notificationSettingId, CancellationToken cancellationToken = default)
    {
        if (notificationSettingId is null) throw new ArgumentNullException(nameof(notificationSettingId));

        var path = ApiEndpoints.DeleteNotificationSetting;
        path = path.Replace("{notification_setting_id}", Uri.EscapeDataString(notificationSettingId));

        return DeleteNoContentAsync(path, null, cancellationToken);
    }
}

using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="PaddleBilling.NET.Models.Requests.ListNotificationsQuery.Status"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<NotificationStatusQuery>))]
public enum NotificationStatusQuery
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Return notifications where the status is delivered. Returned notifications were delivered successfully.</summary>
    [JsonStringEnumMemberName("delivered")]
    Delivered,

    /// <summary>Return notifications where the status is failed. Returned notifications were not delivered successfully and they're not scheduled to be retried.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,

    /// <summary>Return notifications where the status is needs_retry. Returned notifications have not been delivered successfully, but Paddle is scheduled to try to deliver it again.</summary>
    [JsonStringEnumMemberName("needs_retry")]
    NeedsRetry,

    /// <summary>Return notifications where the status is not_attempted. Returned notifications have not been delivered because Paddle hasn't yet tried to deliver them.</summary>
    [JsonStringEnumMemberName("not_attempted")]
    NotAttempted,
}

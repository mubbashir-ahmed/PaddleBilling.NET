using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Where notifications should be sent for this destination.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<NotificationSettingType>))]
public enum NotificationSettingType
{
    /// <summary>Deliver to an email address.</summary>
    [JsonStringEnumMemberName("email")]
    Email,

    /// <summary>Deliver to a webhook endpoint.</summary>
    [JsonStringEnumMemberName("url")]
    Url,
}

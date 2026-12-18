using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Where notifications should be sent for this destination.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<NotificationSettingType>))]
public enum NotificationSettingType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Deliver to an email address.</summary>
    [JsonStringEnumMemberName("email")]
    Email,

    /// <summary>Deliver to a webhook endpoint.</summary>
    [JsonStringEnumMemberName("url")]
    Url,
}

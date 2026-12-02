using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Where the entry originated from.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ActionSource>))]
public enum ActionSource
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Entry originated from an internal system process.</summary>
    [JsonStringEnumMemberName("system")]
    System,

    /// <summary>Entry originated from the Paddle API.</summary>
    [JsonStringEnumMemberName("api")]
    Api,

    /// <summary>Entry originated from the dashboard.</summary>
    [JsonStringEnumMemberName("dashboard")]
    Dashboard,

    /// <summary>Entry originated from the customer portal.</summary>
    [JsonStringEnumMemberName("customer_portal")]
    CustomerPortal,

    /// <summary>Entry originated from Paddle.net.</summary>
    [JsonStringEnumMemberName("support_bot")]
    SupportBot,

    /// <summary>Entry originated from Paddle Retain.</summary>
    [JsonStringEnumMemberName("retain")]
    Retain,

    /// <summary>Entry originated from Paddle Checkout.</summary>
    [JsonStringEnumMemberName("checkout")]
    Checkout,

    /// <summary>Entry originated from an import from an external provider.</summary>
    [JsonStringEnumMemberName("external_provider")]
    ExternalProvider,

    /// <summary>Entry originated from an import from Paddle Classic.</summary>
    [JsonStringEnumMemberName("paddle_classic")]
    PaddleClassic,

    /// <summary>Entry happened before history recording began. Its source couldn't be determined.</summary>
    [JsonStringEnumMemberName("unknown")]
    Unknown,
}

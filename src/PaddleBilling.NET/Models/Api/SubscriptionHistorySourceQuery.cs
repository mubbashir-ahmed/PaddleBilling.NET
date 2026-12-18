using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="PaddleBilling.NET.Models.Requests.ListSubscriptionHistoryQuery.Source"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistorySourceQuery>))]
public enum SubscriptionHistorySourceQuery
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Return history entries where the source is system. The entry originated from an internal system process.</summary>
    [JsonStringEnumMemberName("system")]
    System,

    /// <summary>Return history entries where the source is api. The entry originated from the Paddle API.</summary>
    [JsonStringEnumMemberName("api")]
    Api,

    /// <summary>Return history entries where the source is dashboard. The entry originated from the dashboard.</summary>
    [JsonStringEnumMemberName("dashboard")]
    Dashboard,

    /// <summary>Return history entries where the source is customer_portal. The entry originated from the customer portal.</summary>
    [JsonStringEnumMemberName("customer_portal")]
    CustomerPortal,

    /// <summary>Return history entries where the source is support_bot. The entry originated from Paddle.net.</summary>
    [JsonStringEnumMemberName("support_bot")]
    SupportBot,

    /// <summary>Return history entries where the source is retain. The entry originated from Paddle Retain.</summary>
    [JsonStringEnumMemberName("retain")]
    Retain,

    /// <summary>Return history entries where the source is checkout. The entry originated from Paddle Checkout.</summary>
    [JsonStringEnumMemberName("checkout")]
    Checkout,

    /// <summary>Return history entries where the source is external_provider. The entry originated from an import from an external provider.</summary>
    [JsonStringEnumMemberName("external_provider")]
    ExternalProvider,

    /// <summary>Return history entries where the source is paddle_classic. The entry originated from an import from Paddle Classic.</summary>
    [JsonStringEnumMemberName("paddle_classic")]
    PaddleClassic,

    /// <summary>Return history entries where the source is unknown. The entry happened before history recording began and its source couldn't be determined.</summary>
    [JsonStringEnumMemberName("unknown")]
    Unknown,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>The type of discount.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDiscountType>))]
public enum SubscriptionHistoryDiscountType
{
    /// <summary>Discount applies to multiple billing periods.</summary>
    [JsonStringEnumMemberName("recurring")]
    Recurring,

    /// <summary>Discount applies to a single billing period.</summary>
    [JsonStringEnumMemberName("one-off")]
    OneOff,
}

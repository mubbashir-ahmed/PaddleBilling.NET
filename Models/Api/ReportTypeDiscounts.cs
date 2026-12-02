using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportTypeDiscounts>))]
public enum ReportTypeDiscounts
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Discounts reports contain information about your product and checkout discounts.</summary>
    [JsonStringEnumMemberName("discounts")]
    Discounts,
}

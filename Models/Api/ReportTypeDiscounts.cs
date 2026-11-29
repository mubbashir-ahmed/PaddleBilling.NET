using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportTypeDiscounts>))]
public enum ReportTypeDiscounts
{
    /// <summary>Discounts reports contain information about your product and checkout discounts.</summary>
    [JsonStringEnumMemberName("discounts")]
    Discounts,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportTypeAdjustments>))]
public enum ReportTypeAdjustments
{
    /// <summary>Adjustments reports contain information about refunds, credits, and chargebacks.</summary>
    [JsonStringEnumMemberName("adjustments")]
    Adjustments,

    /// <summary>Adjustments reports contain information about refunds, credits, and chargebacks. The report is broken down by line item level.</summary>
    [JsonStringEnumMemberName("adjustment_line_items")]
    AdjustmentLineItems,
}

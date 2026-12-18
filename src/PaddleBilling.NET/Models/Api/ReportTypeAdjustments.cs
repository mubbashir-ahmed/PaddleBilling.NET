using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportTypeAdjustments>))]
public enum ReportTypeAdjustments
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Adjustments reports contain information about refunds, credits, and chargebacks.</summary>
    [JsonStringEnumMemberName("adjustments")]
    Adjustments,

    /// <summary>Adjustments reports contain information about refunds, credits, and chargebacks. The report is broken down by line item level.</summary>
    [JsonStringEnumMemberName("adjustment_line_items")]
    AdjustmentLineItems,
}

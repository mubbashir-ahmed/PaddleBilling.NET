namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of the total adjustments by adjustment action.</summary>
public sealed class TransactionAdjustmentsTotalsIncludeBreakdown
{
    /// <summary>Total amount of credit adjustments.</summary>
    public string? Credit { get; set; }

    /// <summary>Total amount of refund adjustments.</summary>
    public string? Refund { get; set; }

    /// <summary>Total amount of chargeback adjustments.</summary>
    public string? Chargeback { get; set; }
}

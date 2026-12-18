namespace PaddleBilling.NET.Models;

/// <summary>Impact of this subscription change. Includes whether the change results in a charge or credit, and totals for prorated amounts.</summary>
public sealed class UpdateSummary
{
    /// <summary>Details of any credit adjustments created for this update. Paddle creates adjustments against existing transactions when prorating.</summary>
    public Money? Credit { get; set; }

    /// <summary>Details of the transaction to be created for this update. Paddle creates a transaction to bill for new charges.</summary>
    public Money? Charge { get; set; }

    /// <summary>Details of the result of credits and charges. Where the total of any credit adjustments is greater than the total charge, the result is a prorated credit; otherwise, the result is a prorated charge.</summary>
    public UpdateSummaryResult? Result { get; set; }
}

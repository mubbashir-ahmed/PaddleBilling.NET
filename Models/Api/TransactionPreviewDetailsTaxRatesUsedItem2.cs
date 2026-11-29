namespace PaddleBilling.NET.Models;

/// <summary>TransactionPreviewDetailsTaxRatesUsedItem2.</summary>
public sealed class TransactionPreviewDetailsTaxRatesUsedItem2
{
    /// <summary>Rate used to calculate tax for this transaction preview.</summary>
    public string? TaxRate { get; set; }

    /// <summary>Calculated totals for the tax applied to this transaction preview.</summary>
    public Totals? Totals { get; set; }
}

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="TransactionDetails.TaxRatesUsed"/>.</summary>
public sealed class TransactionDetailsTaxRatesUsedItem
{
    /// <summary>Rate used to calculate tax for this transaction.</summary>
    public string? TaxRate { get; set; }

    /// <summary>Calculated totals for the tax applied to this transaction.</summary>
    public Totals? Totals { get; set; }
}

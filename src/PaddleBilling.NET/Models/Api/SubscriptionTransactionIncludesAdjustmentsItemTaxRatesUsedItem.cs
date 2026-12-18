namespace PaddleBilling.NET.Models;

/// <summary>List of tax rates applied for this adjustment.</summary>
public sealed class SubscriptionTransactionIncludesAdjustmentsItemTaxRatesUsedItem
{
    /// <summary>Rate used to calculate tax for this adjustment.</summary>
    public string? TaxRate { get; set; }

    /// <summary>Calculated totals for the tax applied to this adjustment.</summary>
    public AdjustmentTaxRatesUsedItemTotals? Totals { get; set; }
}

namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of the totals for a transaction after adjustments.</summary>
public sealed class TransactionTotalsAdjusted
{
    /// <summary>Subtotal before discount, tax, and deductions. If an item, unit price multiplied by quantity.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total tax on the subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Total after tax.</summary>
    public string? Total { get; set; }

    /// <summary>Total due after credits but before any payments.</summary>
    public string? GrandTotal { get; set; }

    /// <summary>Net tax amount included in grand_total. Equals the full tax amount unless credits are applied, in which case this value is proportionally reduced.</summary>
    public string? GrandTotalTax { get; set; }

    /// <summary>Total fee taken by Paddle for this transaction. null until the transaction is completed and the fee is processed.</summary>
    public string? Fee { get; set; }

    /// <summary>Total Paddle fees retained for this adjustment.</summary>
    public string? RetainedFee { get; set; }

    /// <summary>Total earnings for this transaction. This is the total minus the fee. null until the transaction is completed and the fee is processed.</summary>
    public string? Earnings { get; set; }

    /// <summary>Three-letter ISO 4217 currency code of the currency used for this transaction.</summary>
    public CurrencyCode? CurrencyCode { get; set; }
}

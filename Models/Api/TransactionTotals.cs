namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of the total for a transaction. These numbers can be negative when dealing with subscription updates that result in credit.</summary>
public sealed class TransactionTotals
{
    /// <summary>Subtotal before discount, tax, and deductions. If an item, unit price multiplied by quantity.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total discount as a result of any discounts applied. Except for percentage discounts, Paddle applies tax to discounts based on the line item price.tax_mode. If price.tax_mode for a line item is internal, Paddle removes tax from the discount applied.</summary>
    public string? Discount { get; set; }

    /// <summary>Total tax on the subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Total after discount and tax.</summary>
    public string? Total { get; set; }

    /// <summary>Total credit applied to this transaction. This includes credits applied using a customer's credit balance and adjustments to a billed transaction.</summary>
    public string? Credit { get; set; }

    /// <summary>Additional credit generated from negative details.line_items. This credit is added to the customer balance.</summary>
    public string? CreditToBalance { get; set; }

    /// <summary>Total due on a transaction after credits and any payments.</summary>
    public string? Balance { get; set; }

    /// <summary>Total due on a transaction after credits but before any payments.</summary>
    public string? GrandTotal { get; set; }

    /// <summary>Net tax amount included in grand_total. Equals the full tax amount unless credits are applied, in which case this value is proportionally reduced.</summary>
    public string? GrandTotalTax { get; set; }

    /// <summary>Total fee taken by Paddle for this transaction. null until the transaction is completed and the fee is processed.</summary>
    public string? Fee { get; set; }

    /// <summary>Total earnings for this transaction. This is the total minus the Paddle fee. null until the transaction is completed and the fee is processed.</summary>
    public string? Earnings { get; set; }

    /// <summary>Three-letter ISO 4217 currency code of the currency used for this transaction.</summary>
    public CurrencyCode? CurrencyCode { get; set; }
}

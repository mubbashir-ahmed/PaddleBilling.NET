namespace PaddleBilling.NET.Models;

/// <summary>A payout, as sent in <c>payout.*</c> webhooks.</summary>
public sealed class Payout
{
    /// <summary>ID for this payout.</summary>
    public string? Id { get; set; }

    /// <summary>Status of this payout.</summary>
    public PayoutStatus? Status { get; set; }

    /// <summary>Amount paid, or scheduled to be paid, in the lowest denomination for the currency.</summary>
    public string? Amount { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for this payout.</summary>
    public CurrencyCodePayout? CurrencyCode { get; set; }

    /// <summary>Remittance reference that appears on bank statements.</summary>
    public string? RemittanceReference { get; set; }
}

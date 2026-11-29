namespace PaddleBilling.NET.Models;

/// <summary>Represents a credit balance for a customer.</summary>
public sealed class CreditBalance
{
    /// <summary>Paddle ID of the customer that this credit balance is for, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for this credit balance.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>Totals for this credit balance. Where a customer has more than one subscription in this currency with a credit balance, includes totals for all subscriptions.</summary>
    public CustomerBalance? Balance { get; set; }
}

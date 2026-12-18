namespace PaddleBilling.NET.Models;

/// <summary>A base representation of monetary value unformatted in the lowest denomination with currency code.</summary>
public sealed class Money
{
    /// <summary>Amount in the lowest denomination for the currency, e.g. 10 USD = 1000 (cents). Although represented as a string, this value must be a valid integer.</summary>
    public string? Amount { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code.</summary>
    public CurrencyCode? CurrencyCode { get; set; }
}

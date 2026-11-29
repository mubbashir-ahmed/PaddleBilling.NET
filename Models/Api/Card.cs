namespace PaddleBilling.NET.Models;

/// <summary>Card metadata</summary>
public sealed class Card
{
    /// <summary>Type of credit or debit card used to pay.</summary>
    public CardType? Type { get; set; }

    /// <summary>Last four digits of the card used to pay.</summary>
    public string? Last4 { get; set; }

    /// <summary>Month of the expiry date of the card used to pay.</summary>
    public int? ExpiryMonth { get; set; }

    /// <summary>Year of the expiry date of the card used to pay.</summary>
    public int? ExpiryYear { get; set; }

    /// <summary>The name on the card used to pay.</summary>
    public string? CardholderName { get; set; }
}

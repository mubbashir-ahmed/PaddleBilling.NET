namespace PaddleBilling.NET.Models;

/// <summary>Information about the Korean credit or debit card used to pay.</summary>
public sealed class SouthKoreaLocalCard
{
    /// <summary>Type of Korean credit or debit card used to pay.</summary>
    public SouthKoreaLocalCardType? Type { get; set; }

    /// <summary>Last four digits of the card used to pay.</summary>
    public string? Last4 { get; set; }
}

namespace PaddleBilling.NET.Models;

/// <summary>Revised address information for this transaction.</summary>
public sealed class TransactionReviseAddress
{
    /// <summary>Revised first line of the address for this transaction.</summary>
    public string? FirstLine { get; set; }

    /// <summary>Revised second line of the address for this transaction.</summary>
    public string? SecondLine { get; set; }

    /// <summary>Revised city of the address for this transaction.</summary>
    public string? City { get; set; }

    /// <summary>Revised state, county, or region of the address for this transaction.</summary>
    public string? Region { get; set; }
}

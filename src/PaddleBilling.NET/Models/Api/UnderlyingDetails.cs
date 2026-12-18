namespace PaddleBilling.NET.Models;

/// <summary>Information about the underlying payment method used to pay. Populated for payment methods that offer multiple payment options, like korea_local. Deprecated - use top-level type objects instead.</summary>
public sealed class UnderlyingDetails
{
    /// <summary>Information about the Korean payment method used to pay. null unless the type is korea_local. Deprecated - use top-level type objects instead.</summary>
    public KoreaLocalUnderlyingDetails? KoreaLocal { get; set; }
}

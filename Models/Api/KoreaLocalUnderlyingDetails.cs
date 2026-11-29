namespace PaddleBilling.NET.Models;

/// <summary>Information about the Korean payment method used to pay. null unless the type is korea_local. Deprecated - use top-level type objects instead.</summary>
public sealed class KoreaLocalUnderlyingDetails
{
    /// <summary>Type of Korean payment method used to pay. Deprecated - use top-level type objects instead.</summary>
    public KoreaLocalUnderlyingPaymentMethodType? Type { get; set; }
}

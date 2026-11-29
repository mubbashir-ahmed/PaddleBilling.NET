namespace PaddleBilling.NET.Models;

/// <summary>Represents a customer payment method entity.</summary>
public sealed class CustomerPaymentMethod
{
    /// <summary>Unique Paddle ID for this payment method entity, prefixed with paymtd_.</summary>
    public string? Id { get; set; }

    /// <summary>Paddle ID of the customer that this payment method is saved for, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Paddle ID of the address for this payment method, prefixed with add_.</summary>
    public string? AddressId { get; set; }

    /// <summary>Type of payment method saved.</summary>
    public CustomerPaymentMethodType? Type { get; set; }

    /// <summary>Card metadata</summary>
    public Card? Card { get; set; }

    /// <summary>PayPal metadata</summary>
    public Paypal? Paypal { get; set; }

    /// <summary>Information about the underlying payment method used to pay. Populated for payment methods that offer multiple payment options, like korea_local. Deprecated - use top-level type objects instead.</summary>
    public UnderlyingDetails? UnderlyingDetails { get; set; }

    /// <summary>Information about the Korean credit or debit card used to pay.</summary>
    public SouthKoreaLocalCard? SouthKoreaLocalCard { get; set; }

    /// <summary>Describes how this payment method was saved.</summary>
    public CustomerPaymentMethodOrigin? Origin { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was saved. Set automatically by Paddle.</summary>
    public DateTimeOffset? SavedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}

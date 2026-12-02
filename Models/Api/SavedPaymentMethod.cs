namespace PaddleBilling.NET.Models;

/// <summary>A saved payment method, as sent in <c>payment_method.*</c> webhooks.</summary>
public sealed class SavedPaymentMethod
{
    /// <summary>Unique Paddle ID for this payment method entity, prefixed with paymtd_.</summary>
    public string? Id { get; set; }

    /// <summary>Paddle ID of the customer that this payment method is saved for, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Paddle ID of the address for this payment method, prefixed with add_.</summary>
    public string? AddressId { get; set; }

    /// <summary>Type of payment method saved.</summary>
    public CustomerPaymentMethodType? Type { get; set; }

    /// <summary>Describes how this payment method was saved.</summary>
    public CustomerPaymentMethodOrigin? Origin { get; set; }

    /// <summary>RFC 3339 datetime string of when this payment method was saved.</summary>
    public DateTimeOffset? SavedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this payment method was last updated.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Why this payment method was deleted. Only sent in payment_method.deleted.</summary>
    public PaymentMethodDeletionReason? DeletionReason { get; set; }
}

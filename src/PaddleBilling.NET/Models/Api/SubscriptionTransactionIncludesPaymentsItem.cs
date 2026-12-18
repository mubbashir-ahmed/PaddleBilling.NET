namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="SubscriptionTransactionIncludes.Payments"/>.</summary>
public sealed class SubscriptionTransactionIncludesPaymentsItem
{
    /// <summary>UUID for this payment attempt.</summary>
    public string? PaymentAttemptId { get; set; }

    /// <summary>UUID for the stored payment method used for this payment attempt. Deprecated - use payment_method_id instead.</summary>
    public string? StoredPaymentMethodId { get; set; }

    /// <summary>Unique Paddle ID for this payment method entity, prefixed with paymtd_.</summary>
    public string? PaymentMethodId { get; set; }

    /// <summary>Amount for collection in the lowest denomination of a currency (e.g. cents for USD).</summary>
    public string? Amount { get; set; }

    /// <summary>Status of this payment attempt.</summary>
    public PaymentAttemptStatus? Status { get; set; }

    /// <summary>Reason why a payment attempt failed. Returns null if payment captured successfully.</summary>
    public ErrorCode? ErrorCode { get; set; }

    /// <summary>Information about the payment method used for a payment attempt.</summary>
    public MethodDetails? MethodDetails { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? CapturedAt { get; set; }
}

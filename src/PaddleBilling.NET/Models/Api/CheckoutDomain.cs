namespace PaddleBilling.NET.Models;

/// <summary>Represents a checkout domain entity.</summary>
public sealed class CheckoutDomain
{
    /// <summary>Unique Paddle ID for this checkout domain entity, prefixed with chedom_.</summary>
    public string? Id { get; set; }

    /// <summary>Checkout domain name.</summary>
    public string? Domain { get; set; }

    /// <summary>Approval status of this checkout domain. Checkout domains are created as pending_review. It can be pending_review, approved, rejected, in_review, or action_required.</summary>
    public CheckoutDomainApprovalStatus? Status { get; set; }

    /// <summary>Payment method verification status for this checkout domain.</summary>
    public CheckoutDomainPaymentMethodVerification? PaymentMethodVerification { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}

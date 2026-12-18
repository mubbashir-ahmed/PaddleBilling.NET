namespace PaddleBilling.NET.Models;

/// <summary>Apple Pay verification status for this checkout domain.</summary>
public sealed class CheckoutDomainApplePayVerification
{
    /// <summary>Payment method verification status for this checkout domain.</summary>
    public CheckoutDomainPaymentMethodVerificationStatus? Status { get; set; }
}

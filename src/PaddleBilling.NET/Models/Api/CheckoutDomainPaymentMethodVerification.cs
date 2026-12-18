namespace PaddleBilling.NET.Models;

/// <summary>Payment method verification status for this checkout domain.</summary>
public sealed class CheckoutDomainPaymentMethodVerification
{
    /// <summary>Apple Pay verification status for this checkout domain.</summary>
    public CheckoutDomainApplePayVerification? ApplePay { get; set; }
}

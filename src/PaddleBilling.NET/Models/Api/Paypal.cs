namespace PaddleBilling.NET.Models;

/// <summary>PayPal metadata</summary>
public sealed class Paypal
{
    /// <summary>Email address associated with the PayPal account.</summary>
    public string? Email { get; set; }

    /// <summary>PayPal payment method identifier.</summary>
    public string? Reference { get; set; }
}

namespace PaddleBilling.NET.Models;

/// <summary>PayPal payment attempt metadata</summary>
public sealed class TransactionPaypal
{
    /// <summary>Email address associated with the PayPal account.</summary>
    public string? Email { get; set; }

    /// <summary>PayPal billing agreement identifier. Only populated for subscription payments where a billing agreement was created between the customer and PayPal. null for one-off PayPal payments.</summary>
    public string? Reference { get; set; }
}

namespace PaddleBilling.NET.Models;

/// <summary>Paddle Checkout details for this transaction. You may pass a URL when creating or updating an automatically-collected transaction, or when creating or updating a manually-collected transaction where billing_details.enable_checkout is true.</summary>
public sealed class TransactionCheckoutCreate
{
    /// <summary>Checkout URL to use for the payment link for this transaction. Pass the URL for an approved domain, or null to set to your default payment URL. Paddle returns a unique payment link composed of the URL passed or your default payment URL + ?_ptxn= and the Paddle ID for this transaction.</summary>
    public string? Url { get; set; }
}

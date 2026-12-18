namespace PaddleBilling.NET.Models;

/// <summary>Discount offered in a checkout recovery email.</summary>
public sealed class CheckoutRecoveryDiscount
{
    /// <summary>Kind of discount. percentage is the only kind.</summary>
    public CheckoutRecoveryDiscountType? Type { get; set; }

    /// <summary>Percentage taken off the transaction total, as a string containing a whole number from 1 to 100. '10' means 10%.</summary>
    public string? Amount { get; set; }
}

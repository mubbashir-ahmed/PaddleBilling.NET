namespace PaddleBilling.NET.Models;

/// <summary>Represents the balance currency settings for your account.</summary>
public sealed class BalanceCurrency
{
    /// <summary>Currency that your Paddle balance is currently held in and paid out from. Set by Paddle. When you change preferred, Paddle updates this to match. That's immediately if more than one currency is in enabled or your balance is zero, otherwise after your next payout.</summary>
    public BalanceCurrencyCode? Primary { get; set; }

    /// <summary>Currency that you'd like your Paddle balance to be held in and paid out from.</summary>
    public BalanceCurrencyCode? Preferred { get; set; }

    /// <summary>Currencies that are enabled to hold a balance for this account. Set by Paddle.</summary>
    public IReadOnlyList<BalanceCurrencyEnabledItem>? Enabled { get; set; }
}

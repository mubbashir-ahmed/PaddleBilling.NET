namespace PaddleBilling.NET.Models;

/// <summary>Represents the checkout URL settings for your account.</summary>
public sealed class CheckoutUrl
{
    /// <summary>URL that Paddle opens when a checkout is created without a URL of its own. null until set. Must use https. In live accounts, its domain must also be an approved checkout domain for your account. Paddle appends ?_ptxn= and the transaction ID to this URL. The page must have Paddle.js set up to read it and open the checkout.</summary>
    public string? DefaultUrl { get; set; }
}

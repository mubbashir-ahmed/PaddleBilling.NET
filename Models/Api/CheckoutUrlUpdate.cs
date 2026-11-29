using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents the checkout URL settings for your account when updating them.</summary>
public sealed class CheckoutUrlUpdate
{
    /// <summary>URL that Paddle opens when a checkout is created without a URL of its own. Pass null to clear it. Must use https. In live accounts, its domain must also be an approved checkout domain for your account. Paddle appends ?_ptxn= and the transaction ID to this URL. The page must have Paddle.js set up to read it and open the checkout.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? DefaultUrl { get; set; }
}

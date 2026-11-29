using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents the business identity of your account when updating it.</summary>
public sealed class AccountDetailsUpdate
{
    /// <summary>Contact email address for this account. Must be unique across Paddle accounts, so a value already in use returns an account_email_conflict error. You can't clear it, because Paddle uses it for account and payout correspondence.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Email { get; set; }
}

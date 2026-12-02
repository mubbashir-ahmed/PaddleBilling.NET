using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this payment attempt.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<PaymentAttemptStatus>))]
public enum PaymentAttemptStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Authorized but not captured. Payment attempt is incomplete.</summary>
    [JsonStringEnumMemberName("authorized")]
    Authorized,

    /// <summary>Authorized but not captured because it has been flagged as potentially fraudulent. Payment attempt is incomplete.</summary>
    [JsonStringEnumMemberName("authorized_flagged")]
    AuthorizedFlagged,

    /// <summary>Previously authorized payment attempt has been canceled. Typically when authorized_flagged payment attempts are rejected.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,

    /// <summary>Payment captured successfully. Payment attempt is complete.</summary>
    [JsonStringEnumMemberName("captured")]
    Captured,

    /// <summary>Something went wrong and the payment attempt was unsuccessful. Check the error_code for more information.</summary>
    [JsonStringEnumMemberName("error")]
    Error,

    /// <summary>Customer must complete an action for this payment attempt to proceed. Typically means that the payment attempt requires 3DS.</summary>
    [JsonStringEnumMemberName("action_required")]
    ActionRequired,

    /// <summary>Response required from the bank or payment provider. Transaction is pending.</summary>
    [JsonStringEnumMemberName("pending_no_action_required")]
    PendingNoActionRequired,

    /// <summary>New payment attempt created.</summary>
    [JsonStringEnumMemberName("created")]
    Created,

    /// <summary>Payment attempt status not known.</summary>
    [JsonStringEnumMemberName("unknown")]
    Unknown,

    /// <summary>Payment attempt dropped by Paddle.</summary>
    [JsonStringEnumMemberName("dropped")]
    Dropped,
}

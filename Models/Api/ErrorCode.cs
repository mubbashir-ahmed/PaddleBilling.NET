using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Reason why a payment attempt failed. Returns null if payment captured successfully.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ErrorCode>))]
public enum ErrorCode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Cancellation not possible because the amount has already been canceled. Not typically returned for payments.</summary>
    [JsonStringEnumMemberName("already_canceled")]
    AlreadyCanceled,

    /// <summary>Refund is not possible because the amount has already been refunded. Not typically returned for payments.</summary>
    [JsonStringEnumMemberName("already_refunded")]
    AlreadyRefunded,

    /// <summary>Payment required an authentication challenge (e.g. 3DS2 for cards, redirects for APMs). The customer completed the challenge but was not successful.</summary>
    [JsonStringEnumMemberName("authentication_failed")]
    AuthenticationFailed,

    /// <summary>Payment was blocked by one of the seller's configured policy checks.</summary>
    [JsonStringEnumMemberName("blocked_by_policy")]
    BlockedByPolicy,

    /// <summary>Payment method issuer has indicated that the card cannot be used as it is frozen, lost, damaged, or stolen.</summary>
    [JsonStringEnumMemberName("blocked_card")]
    BlockedCard,

    /// <summary>Customer has requested that the mandate for recurring payments be canceled.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,

    /// <summary>Payment method has been declined, with no other information returned.</summary>
    [JsonStringEnumMemberName("declined")]
    Declined,

    /// <summary>Payment method has been declined, and the issuer has indicated that it should not be retried. This could mean the account is closed or the customer revoked authorization to charge the payment method.</summary>
    [JsonStringEnumMemberName("declined_not_retryable")]
    DeclinedNotRetryable,

    /// <summary>Payment method issuer has indicated that this card is expired. Expired cards may also return invalid_payment_details, depending on how a payment is routed.</summary>
    [JsonStringEnumMemberName("expired_card")]
    ExpiredCard,

    /// <summary>Payment method issuer or payment service provider flagged this payment as potentially fraudulent.</summary>
    [JsonStringEnumMemberName("fraud")]
    Fraud,

    /// <summary>Payment method issuer or payment service provider cannot process a payment that is this high or low.</summary>
    [JsonStringEnumMemberName("invalid_amount")]
    InvalidAmount,

    /// <summary>Payment service provider has indicated the payment method isn't valid. This typically means that it's expired. expired_card is returned by the payment method issuer, rather than the payment service provider.</summary>
    [JsonStringEnumMemberName("invalid_payment_details")]
    InvalidPaymentDetails,

    /// <summary>Payment service provider couldn't reach the payment method issuer.</summary>
    [JsonStringEnumMemberName("issuer_unavailable")]
    IssuerUnavailable,

    /// <summary>Payment method declined because of insufficient funds, or fund limits being reached.</summary>
    [JsonStringEnumMemberName("not_enough_balance")]
    NotEnoughBalance,

    /// <summary>Payment method has been declined because the network scheme that the customer selected isn't supported by the payment service provider.</summary>
    [JsonStringEnumMemberName("preferred_network_not_supported")]
    PreferredNetworkNotSupported,

    /// <summary>Payment method has been declined because it's a prepaid card and prepaid cards are blocked on this Paddle account.</summary>
    [JsonStringEnumMemberName("prepaid_card_not_supported")]
    PrepaidCardNotSupported,

    /// <summary>Something went wrong with the payment service provider, with no other information returned.</summary>
    [JsonStringEnumMemberName("psp_error")]
    PspError,

    /// <summary>Payment service provider didn't receive payment method information as they've been redacted.</summary>
    [JsonStringEnumMemberName("redacted_payment_method")]
    RedactedPaymentMethod,

    /// <summary>Something went wrong with the Paddle platform. Try again later, or check status.paddle.com.</summary>
    [JsonStringEnumMemberName("system_error")]
    SystemError,

    /// <summary>Payment method issuer doesn't allow this kind of payment because of limits on the account, or legal or compliance reasons.</summary>
    [JsonStringEnumMemberName("transaction_not_permitted")]
    TransactionNotPermitted,

    /// <summary>Payment attempt unsuccessful, with no other information returned.</summary>
    [JsonStringEnumMemberName("unknown")]
    Unknown,
}

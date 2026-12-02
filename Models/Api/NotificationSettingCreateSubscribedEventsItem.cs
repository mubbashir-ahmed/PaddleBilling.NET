using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of event sent by Paddle, in the format entity.event_type.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<NotificationSettingCreateSubscribedEventsItem>))]
public enum NotificationSettingCreateSubscribedEventsItem
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>An address.created event.</summary>
    [JsonStringEnumMemberName("address.created")]
    AddressCreated,

    /// <summary>An address.imported event.</summary>
    [JsonStringEnumMemberName("address.imported")]
    AddressImported,

    /// <summary>An address.updated event.</summary>
    [JsonStringEnumMemberName("address.updated")]
    AddressUpdated,

    /// <summary>An adjustment.created event.</summary>
    [JsonStringEnumMemberName("adjustment.created")]
    AdjustmentCreated,

    /// <summary>An adjustment.updated event.</summary>
    [JsonStringEnumMemberName("adjustment.updated")]
    AdjustmentUpdated,

    /// <summary>An api_key.created event.</summary>
    [JsonStringEnumMemberName("api_key.created")]
    ApiKeyCreated,

    /// <summary>An api_key.expired event.</summary>
    [JsonStringEnumMemberName("api_key.expired")]
    ApiKeyExpired,

    /// <summary>An api_key.expiring event.</summary>
    [JsonStringEnumMemberName("api_key.expiring")]
    ApiKeyExpiring,

    /// <summary>An api_key.revoked event.</summary>
    [JsonStringEnumMemberName("api_key.revoked")]
    ApiKeyRevoked,

    /// <summary>An api_key.updated event.</summary>
    [JsonStringEnumMemberName("api_key.updated")]
    ApiKeyUpdated,

    /// <summary>An api_key_exposure.created event.</summary>
    [JsonStringEnumMemberName("api_key_exposure.created")]
    ApiKeyExposureCreated,

    /// <summary>A business.created event.</summary>
    [JsonStringEnumMemberName("business.created")]
    BusinessCreated,

    /// <summary>A business.imported event.</summary>
    [JsonStringEnumMemberName("business.imported")]
    BusinessImported,

    /// <summary>A business.updated event.</summary>
    [JsonStringEnumMemberName("business.updated")]
    BusinessUpdated,

    /// <summary>A client_token.created event.</summary>
    [JsonStringEnumMemberName("client_token.created")]
    ClientTokenCreated,

    /// <summary>A client_token.revoked event.</summary>
    [JsonStringEnumMemberName("client_token.revoked")]
    ClientTokenRevoked,

    /// <summary>A client_token.updated event.</summary>
    [JsonStringEnumMemberName("client_token.updated")]
    ClientTokenUpdated,

    /// <summary>A customer.created event.</summary>
    [JsonStringEnumMemberName("customer.created")]
    CustomerCreated,

    /// <summary>A customer.imported event.</summary>
    [JsonStringEnumMemberName("customer.imported")]
    CustomerImported,

    /// <summary>A customer.updated event.</summary>
    [JsonStringEnumMemberName("customer.updated")]
    CustomerUpdated,

    /// <summary>A discount.created event.</summary>
    [JsonStringEnumMemberName("discount.created")]
    DiscountCreated,

    /// <summary>A discount.imported event.</summary>
    [JsonStringEnumMemberName("discount.imported")]
    DiscountImported,

    /// <summary>A discount.updated event.</summary>
    [JsonStringEnumMemberName("discount.updated")]
    DiscountUpdated,

    /// <summary>A discount_group.created event.</summary>
    [JsonStringEnumMemberName("discount_group.created")]
    DiscountGroupCreated,

    /// <summary>A discount_group.updated event.</summary>
    [JsonStringEnumMemberName("discount_group.updated")]
    DiscountGroupUpdated,

    /// <summary>A payment_method.saved event.</summary>
    [JsonStringEnumMemberName("payment_method.saved")]
    PaymentMethodSaved,

    /// <summary>A payment_method.deleted event.</summary>
    [JsonStringEnumMemberName("payment_method.deleted")]
    PaymentMethodDeleted,

    /// <summary>A payout.created event.</summary>
    [JsonStringEnumMemberName("payout.created")]
    PayoutCreated,

    /// <summary>A payout.paid event.</summary>
    [JsonStringEnumMemberName("payout.paid")]
    PayoutPaid,

    /// <summary>A price.created event.</summary>
    [JsonStringEnumMemberName("price.created")]
    PriceCreated,

    /// <summary>A price.imported event.</summary>
    [JsonStringEnumMemberName("price.imported")]
    PriceImported,

    /// <summary>A price.updated event.</summary>
    [JsonStringEnumMemberName("price.updated")]
    PriceUpdated,

    /// <summary>A product.created event.</summary>
    [JsonStringEnumMemberName("product.created")]
    ProductCreated,

    /// <summary>A product.imported event.</summary>
    [JsonStringEnumMemberName("product.imported")]
    ProductImported,

    /// <summary>A product.updated event.</summary>
    [JsonStringEnumMemberName("product.updated")]
    ProductUpdated,

    /// <summary>A report.created event.</summary>
    [JsonStringEnumMemberName("report.created")]
    ReportCreated,

    /// <summary>A report.updated event.</summary>
    [JsonStringEnumMemberName("report.updated")]
    ReportUpdated,

    /// <summary>A subscription.activated event.</summary>
    [JsonStringEnumMemberName("subscription.activated")]
    SubscriptionActivated,

    /// <summary>A subscription.canceled event.</summary>
    [JsonStringEnumMemberName("subscription.canceled")]
    SubscriptionCanceled,

    /// <summary>A subscription.created event.</summary>
    [JsonStringEnumMemberName("subscription.created")]
    SubscriptionCreated,

    /// <summary>A subscription.imported event.</summary>
    [JsonStringEnumMemberName("subscription.imported")]
    SubscriptionImported,

    /// <summary>A subscription.past_due event.</summary>
    [JsonStringEnumMemberName("subscription.past_due")]
    SubscriptionPastDue,

    /// <summary>A subscription.paused event.</summary>
    [JsonStringEnumMemberName("subscription.paused")]
    SubscriptionPaused,

    /// <summary>A subscription.resumed event.</summary>
    [JsonStringEnumMemberName("subscription.resumed")]
    SubscriptionResumed,

    /// <summary>A subscription.trialing event.</summary>
    [JsonStringEnumMemberName("subscription.trialing")]
    SubscriptionTrialing,

    /// <summary>A subscription.updated event.</summary>
    [JsonStringEnumMemberName("subscription.updated")]
    SubscriptionUpdated,

    /// <summary>A transaction.billed event.</summary>
    [JsonStringEnumMemberName("transaction.billed")]
    TransactionBilled,

    /// <summary>A transaction.canceled event.</summary>
    [JsonStringEnumMemberName("transaction.canceled")]
    TransactionCanceled,

    /// <summary>A transaction.completed event.</summary>
    [JsonStringEnumMemberName("transaction.completed")]
    TransactionCompleted,

    /// <summary>A transaction.created event.</summary>
    [JsonStringEnumMemberName("transaction.created")]
    TransactionCreated,

    /// <summary>A transaction.paid event.</summary>
    [JsonStringEnumMemberName("transaction.paid")]
    TransactionPaid,

    /// <summary>A transaction.past_due event.</summary>
    [JsonStringEnumMemberName("transaction.past_due")]
    TransactionPastDue,

    /// <summary>A transaction.payment_failed event.</summary>
    [JsonStringEnumMemberName("transaction.payment_failed")]
    TransactionPaymentFailed,

    /// <summary>A transaction.ready event.</summary>
    [JsonStringEnumMemberName("transaction.ready")]
    TransactionReady,

    /// <summary>A transaction.revised event.</summary>
    [JsonStringEnumMemberName("transaction.revised")]
    TransactionRevised,

    /// <summary>A transaction.updated event.</summary>
    [JsonStringEnumMemberName("transaction.updated")]
    TransactionUpdated,
}

namespace PaddleBilling.NET.Models.Webhooks.Events;

/// <summary>Paddle <c>event_type</c> values.</summary>
public static class WebhookEventNames
{
    /// <summary>An address.created event.</summary>
    public const string AddressCreated = "address.created";

    /// <summary>An address.imported event.</summary>
    public const string AddressImported = "address.imported";

    /// <summary>An address.updated event.</summary>
    public const string AddressUpdated = "address.updated";

    /// <summary>An adjustment.created event.</summary>
    public const string AdjustmentCreated = "adjustment.created";

    /// <summary>An adjustment.updated event.</summary>
    public const string AdjustmentUpdated = "adjustment.updated";

    /// <summary>An api_key.created event.</summary>
    public const string ApiKeyCreated = "api_key.created";

    /// <summary>An api_key.expired event.</summary>
    public const string ApiKeyExpired = "api_key.expired";

    /// <summary>An api_key.expiring event.</summary>
    public const string ApiKeyExpiring = "api_key.expiring";

    /// <summary>An api_key.revoked event.</summary>
    public const string ApiKeyRevoked = "api_key.revoked";

    /// <summary>An api_key.updated event.</summary>
    public const string ApiKeyUpdated = "api_key.updated";

    /// <summary>An api_key_exposure.created event.</summary>
    public const string ApiKeyExposureCreated = "api_key_exposure.created";

    /// <summary>An api_key_rotation.created event.</summary>
    public const string ApiKeyRotationCreated = "api_key_rotation.created";

    /// <summary>An api_key_rotation.updated event.</summary>
    public const string ApiKeyRotationUpdated = "api_key_rotation.updated";

    /// <summary>A business.created event.</summary>
    public const string BusinessCreated = "business.created";

    /// <summary>A business.imported event.</summary>
    public const string BusinessImported = "business.imported";

    /// <summary>A business.updated event.</summary>
    public const string BusinessUpdated = "business.updated";

    /// <summary>A client_token.created event.</summary>
    public const string ClientTokenCreated = "client_token.created";

    /// <summary>A client_token.revoked event.</summary>
    public const string ClientTokenRevoked = "client_token.revoked";

    /// <summary>A client_token.updated event.</summary>
    public const string ClientTokenUpdated = "client_token.updated";

    /// <summary>A customer.created event.</summary>
    public const string CustomerCreated = "customer.created";

    /// <summary>A customer.imported event.</summary>
    public const string CustomerImported = "customer.imported";

    /// <summary>A customer.updated event.</summary>
    public const string CustomerUpdated = "customer.updated";

    /// <summary>A discount.created event.</summary>
    public const string DiscountCreated = "discount.created";

    /// <summary>A discount.imported event.</summary>
    public const string DiscountImported = "discount.imported";

    /// <summary>A discount.updated event.</summary>
    public const string DiscountUpdated = "discount.updated";

    /// <summary>A discount_group.created event.</summary>
    public const string DiscountGroupCreated = "discount_group.created";

    /// <summary>A discount_group.updated event.</summary>
    public const string DiscountGroupUpdated = "discount_group.updated";

    /// <summary>A payment_method.saved event.</summary>
    public const string PaymentMethodSaved = "payment_method.saved";

    /// <summary>A payment_method.deleted event.</summary>
    public const string PaymentMethodDeleted = "payment_method.deleted";

    /// <summary>A payout.created event.</summary>
    public const string PayoutCreated = "payout.created";

    /// <summary>A payout.paid event.</summary>
    public const string PayoutPaid = "payout.paid";

    /// <summary>A price.created event.</summary>
    public const string PriceCreated = "price.created";

    /// <summary>A price.imported event.</summary>
    public const string PriceImported = "price.imported";

    /// <summary>A price.updated event.</summary>
    public const string PriceUpdated = "price.updated";

    /// <summary>A product.created event.</summary>
    public const string ProductCreated = "product.created";

    /// <summary>A product.imported event.</summary>
    public const string ProductImported = "product.imported";

    /// <summary>A product.updated event.</summary>
    public const string ProductUpdated = "product.updated";

    /// <summary>A report.created event.</summary>
    public const string ReportCreated = "report.created";

    /// <summary>A report.updated event.</summary>
    public const string ReportUpdated = "report.updated";

    /// <summary>A subscription.activated event.</summary>
    public const string SubscriptionActivated = "subscription.activated";

    /// <summary>A subscription.canceled event.</summary>
    public const string SubscriptionCanceled = "subscription.canceled";

    /// <summary>A subscription.created event.</summary>
    public const string SubscriptionCreated = "subscription.created";

    /// <summary>A subscription.imported event.</summary>
    public const string SubscriptionImported = "subscription.imported";

    /// <summary>A subscription.past_due event.</summary>
    public const string SubscriptionPastDue = "subscription.past_due";

    /// <summary>A subscription.paused event.</summary>
    public const string SubscriptionPaused = "subscription.paused";

    /// <summary>A subscription.resumed event.</summary>
    public const string SubscriptionResumed = "subscription.resumed";

    /// <summary>A subscription.trialing event.</summary>
    public const string SubscriptionTrialing = "subscription.trialing";

    /// <summary>A subscription.updated event.</summary>
    public const string SubscriptionUpdated = "subscription.updated";

    /// <summary>A transaction.billed event.</summary>
    public const string TransactionBilled = "transaction.billed";

    /// <summary>A transaction.canceled event.</summary>
    public const string TransactionCanceled = "transaction.canceled";

    /// <summary>A transaction.completed event.</summary>
    public const string TransactionCompleted = "transaction.completed";

    /// <summary>A transaction.created event.</summary>
    public const string TransactionCreated = "transaction.created";

    /// <summary>A transaction.paid event.</summary>
    public const string TransactionPaid = "transaction.paid";

    /// <summary>A transaction.past_due event.</summary>
    public const string TransactionPastDue = "transaction.past_due";

    /// <summary>A transaction.payment_failed event.</summary>
    public const string TransactionPaymentFailed = "transaction.payment_failed";

    /// <summary>A transaction.ready event.</summary>
    public const string TransactionReady = "transaction.ready";

    /// <summary>A transaction.revised event.</summary>
    public const string TransactionRevised = "transaction.revised";

    /// <summary>A transaction.updated event.</summary>
    public const string TransactionUpdated = "transaction.updated";
}

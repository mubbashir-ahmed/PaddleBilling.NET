using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Webhooks.Events;

/// <summary>An address.created event.</summary>
public sealed record AddressCreatedEvent : PaddleBillingWebhookEvent<Address>;

/// <summary>An address.imported event.</summary>
public sealed record AddressImportedEvent : PaddleBillingWebhookEvent<Address>;

/// <summary>An address.updated event.</summary>
public sealed record AddressUpdatedEvent : PaddleBillingWebhookEvent<Address>;

/// <summary>An adjustment.created event.</summary>
public sealed record AdjustmentCreatedEvent : PaddleBillingWebhookEvent<Adjustment>;

/// <summary>An adjustment.updated event.</summary>
public sealed record AdjustmentUpdatedEvent : PaddleBillingWebhookEvent<Adjustment>;

/// <summary>An api_key.created event.</summary>
public sealed record ApiKeyCreatedEvent : PaddleBillingWebhookEvent<ApiKey>;

/// <summary>An api_key.expired event.</summary>
public sealed record ApiKeyExpiredEvent : PaddleBillingWebhookEvent<ApiKey>;

/// <summary>An api_key.expiring event.</summary>
public sealed record ApiKeyExpiringEvent : PaddleBillingWebhookEvent<ApiKey>;

/// <summary>An api_key.revoked event.</summary>
public sealed record ApiKeyRevokedEvent : PaddleBillingWebhookEvent<ApiKey>;

/// <summary>An api_key.updated event.</summary>
public sealed record ApiKeyUpdatedEvent : PaddleBillingWebhookEvent<ApiKey>;

/// <summary>An api_key_exposure.created event.</summary>
public sealed record ApiKeyExposureCreatedEvent : PaddleBillingWebhookEvent<ApiKeyExposure>;

/// <summary>An api_key_rotation.created event. The payload never includes the new secret.</summary>
public sealed record ApiKeyRotationCreatedEvent : PaddleBillingWebhookEvent<ApiKeyRotation>;

/// <summary>An api_key_rotation.updated event: the new secret was first used, or a newer rotation replaced this one.</summary>
public sealed record ApiKeyRotationUpdatedEvent : PaddleBillingWebhookEvent<ApiKeyRotation>;

/// <summary>A business.created event.</summary>
public sealed record BusinessCreatedEvent : PaddleBillingWebhookEvent<Business>;

/// <summary>A business.imported event.</summary>
public sealed record BusinessImportedEvent : PaddleBillingWebhookEvent<Business>;

/// <summary>A business.updated event.</summary>
public sealed record BusinessUpdatedEvent : PaddleBillingWebhookEvent<Business>;

/// <summary>A client_token.created event.</summary>
public sealed record ClientTokenCreatedEvent : PaddleBillingWebhookEvent<ClientToken>;

/// <summary>A client_token.revoked event.</summary>
public sealed record ClientTokenRevokedEvent : PaddleBillingWebhookEvent<ClientToken>;

/// <summary>A client_token.updated event.</summary>
public sealed record ClientTokenUpdatedEvent : PaddleBillingWebhookEvent<ClientToken>;

/// <summary>A customer.created event.</summary>
public sealed record CustomerCreatedEvent : PaddleBillingWebhookEvent<Customer>;

/// <summary>A customer.imported event.</summary>
public sealed record CustomerImportedEvent : PaddleBillingWebhookEvent<Customer>;

/// <summary>A customer.updated event.</summary>
public sealed record CustomerUpdatedEvent : PaddleBillingWebhookEvent<Customer>;

/// <summary>A discount.created event.</summary>
public sealed record DiscountCreatedEvent : PaddleBillingWebhookEvent<Discount>;

/// <summary>A discount.imported event.</summary>
public sealed record DiscountImportedEvent : PaddleBillingWebhookEvent<Discount>;

/// <summary>A discount.updated event.</summary>
public sealed record DiscountUpdatedEvent : PaddleBillingWebhookEvent<Discount>;

/// <summary>A discount_group.created event.</summary>
public sealed record DiscountGroupCreatedEvent : PaddleBillingWebhookEvent<DiscountGroup>;

/// <summary>A discount_group.updated event.</summary>
public sealed record DiscountGroupUpdatedEvent : PaddleBillingWebhookEvent<DiscountGroup>;

/// <summary>A payment_method.saved event.</summary>
public sealed record PaymentMethodSavedEvent : PaddleBillingWebhookEvent<SavedPaymentMethod>;

/// <summary>A payment_method.deleted event.</summary>
public sealed record PaymentMethodDeletedEvent : PaddleBillingWebhookEvent<SavedPaymentMethod>;

/// <summary>A payout.created event.</summary>
public sealed record PayoutCreatedEvent : PaddleBillingWebhookEvent<Payout>;

/// <summary>A payout.paid event.</summary>
public sealed record PayoutPaidEvent : PaddleBillingWebhookEvent<Payout>;

/// <summary>A price.created event.</summary>
public sealed record PriceCreatedEvent : PaddleBillingWebhookEvent<Price>;

/// <summary>A price.imported event.</summary>
public sealed record PriceImportedEvent : PaddleBillingWebhookEvent<Price>;

/// <summary>A price.updated event.</summary>
public sealed record PriceUpdatedEvent : PaddleBillingWebhookEvent<Price>;

/// <summary>A product.created event.</summary>
public sealed record ProductCreatedEvent : PaddleBillingWebhookEvent<Product>;

/// <summary>A product.imported event.</summary>
public sealed record ProductImportedEvent : PaddleBillingWebhookEvent<Product>;

/// <summary>A product.updated event.</summary>
public sealed record ProductUpdatedEvent : PaddleBillingWebhookEvent<Product>;

/// <summary>A report.created event.</summary>
public sealed record ReportCreatedEvent : PaddleBillingWebhookEvent<Report>;

/// <summary>A report.updated event.</summary>
public sealed record ReportUpdatedEvent : PaddleBillingWebhookEvent<Report>;

/// <summary>A subscription.activated event.</summary>
public sealed record SubscriptionActivatedEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A subscription.canceled event.</summary>
public sealed record SubscriptionCanceledEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A subscription.created event.</summary>
public sealed record SubscriptionCreatedEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A subscription.imported event.</summary>
public sealed record SubscriptionImportedEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A subscription.past_due event.</summary>
public sealed record SubscriptionPastDueEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A subscription.paused event.</summary>
public sealed record SubscriptionPausedEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A subscription.resumed event.</summary>
public sealed record SubscriptionResumedEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A subscription.trialing event.</summary>
public sealed record SubscriptionTrialingEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A subscription.updated event.</summary>
public sealed record SubscriptionUpdatedEvent : PaddleBillingWebhookEvent<Subscription>;

/// <summary>A transaction.billed event.</summary>
public sealed record TransactionBilledEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.canceled event.</summary>
public sealed record TransactionCanceledEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.completed event.</summary>
public sealed record TransactionCompletedEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.created event.</summary>
public sealed record TransactionCreatedEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.paid event.</summary>
public sealed record TransactionPaidEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.past_due event.</summary>
public sealed record TransactionPastDueEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.payment_failed event.</summary>
public sealed record TransactionPaymentFailedEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.ready event.</summary>
public sealed record TransactionReadyEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.revised event.</summary>
public sealed record TransactionRevisedEvent : PaddleBillingWebhookEvent<Transaction>;

/// <summary>A transaction.updated event.</summary>
public sealed record TransactionUpdatedEvent : PaddleBillingWebhookEvent<Transaction>;

using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a subscription preview when previewing a subscription.</summary>
public sealed class SubscriptionPreview
{
    /// <summary>Status of this subscription. Set automatically by Paddle. Use the pause subscription or cancel subscription operations to change.</summary>
    public StatusSubscription? Status { get; set; }

    /// <summary>Paddle ID of the customer that this subscription is for, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Paddle ID of the address that this subscription is for, prefixed with add_.</summary>
    public string? AddressId { get; set; }

    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    public string? BusinessId { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code. Transactions for this subscription are created in this currency. Must be USD, EUR, or GBP if collection_mode is manual.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? StartedAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? FirstBilledAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? NextBilledAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? PausedAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? CanceledAt { get; set; }

    /// <summary>Details of the discount applied to this subscription.</summary>
    public SubscriptionDiscount? Discount { get; set; }

    /// <summary>How payment is collected for transactions created for this subscription. automatic for checkout, manual for invoices.</summary>
    public CollectionMode? CollectionMode { get; set; }

    /// <summary>Details for invoicing. Required if collection_mode is manual.</summary>
    public BillingDetails? BillingDetails { get; set; }

    /// <summary>Current billing period for this subscription. Set automatically by Paddle based on the billing cycle. null for paused and canceled subscriptions.</summary>
    public TimePeriod? CurrentBillingPeriod { get; set; }

    /// <summary>How often this subscription renews. Set automatically by Paddle based on the prices on this subscription.</summary>
    public Duration? BillingCycle { get; set; }

    /// <summary>Change that's scheduled to be applied to a subscription. Use the pause subscription, cancel subscription, and resume subscription operations to create scheduled changes. null if no scheduled changes.</summary>
    public SubscriptionScheduledChange? ScheduledChange { get; set; }

    /// <summary>Customer portal deep links for this subscription. Authenticated links are only returned when your API key has Customer portal session (Write) permission. For security, the token appended to authenticated links is temporary. You shouldn't store them.</summary>
    public SubscriptionManagementUrls? ManagementUrls { get; set; }

    /// <summary>List of items on this subscription. Only recurring items are returned.</summary>
    public IReadOnlyList<SubscriptionPreviewItemsItem>? Items { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Preview of the next transaction for this subscription. May include prorated charges that aren't yet billed and one-time charges. null if the subscription is scheduled to cancel or pause.</summary>
    public SubscriptionNextTransaction? ImmediateTransaction { get; set; }

    /// <summary>Preview of the next transaction for this subscription. May include prorated charges that aren't yet billed and one-time charges. null if the subscription is scheduled to cancel or pause.</summary>
    public SubscriptionNextTransaction? NextTransaction { get; set; }

    /// <summary>Preview of the recurring transaction for this subscription. This is what the customer can expect to be billed when there are no prorated or one-time charges.</summary>
    public TransactionPreviewDetails? RecurringTransactionDetails { get; set; }

    /// <summary>Impact of this subscription change. Includes whether the change results in a charge or credit, and totals for prorated amounts.</summary>
    public UpdateSummary? UpdateSummary { get; set; }

    /// <summary>Import information for the subscription entity. null if this entity is not imported.</summary>
    public ImportMetaSubscription? ImportMeta { get; set; }

    /// <summary>List of active consent requirements for the subscription's current billing period.</summary>
    public IReadOnlyList<SubscriptionPreviewConsentRequirementsItem>? ConsentRequirements { get; set; }
}

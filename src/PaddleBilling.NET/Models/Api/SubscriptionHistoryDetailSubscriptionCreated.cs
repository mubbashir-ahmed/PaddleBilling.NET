using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_created actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionCreated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionCreatedAction? Action { get; set; }

    /// <summary>Status of this subscription. Set automatically by Paddle. Use the pause subscription or cancel subscription operations to change.</summary>
    public StatusSubscription? Status { get; set; }

    /// <summary>How payment is collected. automatic for checkout, manual for invoices.</summary>
    public CollectionMode? CollectionMode { get; set; }

    /// <summary>Details for invoicing. Required if collection_mode is manual.</summary>
    public BillingDetails? BillingDetails { get; set; }

    /// <summary>Represents a customer entity.</summary>
    public Customer? Customer { get; set; }

    /// <summary>Represents an address entity.</summary>
    public Address? Address { get; set; }

    /// <summary>Represents a business entity.</summary>
    public Business? Business { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>Current billing period of the subscription when it was created.</summary>
    public TimePeriod? CurrentBillingPeriod { get; set; }

    /// <summary>Billing cycle of the subscription when it was created.</summary>
    public Duration? BillingCycle { get; set; }

    /// <summary>Items on the subscription when it was created.</summary>
    public IReadOnlyList<SubscriptionHistoryDetailSubscriptionCreatedItemsItem>? Items { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Details of a discount on a subscription at the time of a history entry.</summary>
    public SubscriptionHistoryDiscount? Discount { get; set; }

    /// <summary>Whether the subscription had a payment method when it was created. null if this couldn't be determined.</summary>
    public bool? HasPaymentMethod { get; set; }
}

using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a subscription entity when updating subscriptions.</summary>
public sealed class SubscriptionUpdate
{
    /// <summary>Paddle ID of the customer that this subscription is for, prefixed with ctm_. Include to change the customer for a subscription.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? CustomerId { get; set; }

    /// <summary>Paddle ID of the address that this subscription is for, prefixed with add_. Include to change the address for a subscription.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? AddressId { get; set; }

    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? BusinessId { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code. Include to change the currency that a subscription bills in. When changing collection_mode to manual, you may need to change currency code to USD, EUR, or GBP.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CurrencyCode>? CurrencyCode { get; set; }

    /// <summary>RFC 3339 datetime string of when this subscription is next scheduled to be billed. Include to change the next billing date.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DateTimeOffset>? NextBilledAt { get; set; }

    /// <summary>Details of the discount applied to this subscription. Include to add a discount to a subscription. null to remove a discount.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<SubscriptionUpdateDiscount>? Discount { get; set; }

    /// <summary>How payment is collected for transactions created for this subscription. automatic for checkout, manual for invoices.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CollectionMode>? CollectionMode { get; set; }

    /// <summary>Details for invoicing. Required if collection_mode is manual.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<BillingDetailsUpdate>? BillingDetails { get; set; }

    /// <summary>
    /// Set to <c>true</c> to remove the change that's scheduled for this subscription (sent as <c>scheduled_change: null</c>).
    /// Paddle only lets you clear a scheduled change here. Use the pause, cancel, and resume operations to create one.
    /// </summary>
    [JsonIgnore]
    public bool RemoveScheduledChange { get; set; }

    [JsonInclude]
    [JsonPropertyName("scheduled_change")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal Optional<object>? ScheduledChangeValue => RemoveScheduledChange ? Optional<object>.Null : null;

    /// <summary>List of items on this subscription. Only recurring items may be added. Send the complete list of items that should be on this subscription, including existing items to retain.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<IReadOnlyList<SubscriptionUpdateItem>>? Items { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<JsonElement>? CustomData { get; set; }

    /// <summary>How Paddle should handle proration calculation for changes made to a subscription or its items. Required when making changes that impact billing. For automatically-collected subscriptions, responses may take longer than usual if a proration billing mode that collects for payment immediately is used.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<SubscriptionUpdateProrationBillingMode>? ProrationBillingMode { get; set; }

    /// <summary>How Paddle should handle changes made to a subscription or its items if the payment fails during update. If omitted, defaults to prevent_change.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<SubscriptionOnPaymentFailure>? OnPaymentFailure { get; set; }
}

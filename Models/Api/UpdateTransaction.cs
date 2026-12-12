using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a transaction entity when updating transactions.</summary>
public sealed class UpdateTransaction
{
    /// <summary>Status of this transaction. You may set a transaction to billed or canceled. Billed transactions cannot be updated, only canceled. For manually-collected transactions, marking as billed is essentially issuing an invoice. You can cancel transactions that are draft, ready, billed, or past_due, except transactions that Paddle created for a subscription and automatically-collected transactions that are past_due.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<TransactionStatus>? Status { get; set; }

    /// <summary>Unique Paddle ID for this customer entity, prefixed with ctm_.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? CustomerId { get; set; }

    /// <summary>Unique Paddle ID for this address entity, prefixed with add_.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? AddressId { get; set; }

    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? BusinessId { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<JsonElement>? CustomData { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CurrencyCode>? CurrencyCode { get; set; }

    /// <summary>How this transaction was created.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<TransactionOrigin>? Origin { get; set; }

    /// <summary>How payment is collected for this transaction. automatic for checkout, manual for invoices.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CollectionMode>? CollectionMode { get; set; }

    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? DiscountId { get; set; }

    /// <summary>Represents a discount entity for a custom, non-catalog discount.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DiscountCustom>? Discount { get; set; }

    /// <summary>Details for invoicing. Required if collection_mode is manual.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<BillingDetailsUpdate>? BillingDetails { get; set; }

    /// <summary>Time period that this transaction is for. Set automatically by Paddle for subscription renewals to describe the period that charges are for.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<TimePeriod>? BillingPeriod { get; set; }

    /// <summary>List of items on this transaction. When making a request, each object must contain either a price_id or a price object, and a quantity. Include a price_id to charge for an existing catalog item, or a price object to charge for a non-catalog item.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<IReadOnlyList<TransactionItemCreate>>? Items { get; set; }

    /// <summary>Paddle Checkout details for this transaction. You may pass a URL when creating or updating an automatically-collected transaction, or when creating or updating a manually-collected transaction where billing_details.enable_checkout is true.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<TransactionCheckoutCreate>? Checkout { get; set; }
}

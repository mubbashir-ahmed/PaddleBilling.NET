using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a transaction entity when creating transactions.</summary>
public sealed class TransactionCreate
{
    /// <summary>Status of this transaction. You may set a transaction to billed when creating, or omit to let Paddle set the status. Transactions are created as ready if they have an address_id, customer_id, and items, otherwise they are created as draft. Marking as billed when creating is typically used when working with manually-collected transactions as part of an invoicing workflow. Billed transactions cannot be updated, only canceled.</summary>
    public TransactionStatusCreate? Status { get; set; }

    /// <summary>Unique Paddle ID for this customer entity, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Unique Paddle ID for this address entity, prefixed with add_.</summary>
    public string? AddressId { get; set; }

    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    public string? BusinessId { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>How payment is collected for this transaction. automatic for checkout, manual for invoices. If omitted, defaults to automatic.</summary>
    public CollectionMode? CollectionMode { get; set; }

    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    public string? DiscountId { get; set; }

    /// <summary>Represents a discount entity for a custom, non-catalog discount.</summary>
    public DiscountCustom? Discount { get; set; }

    /// <summary>Details for invoicing. Required if collection_mode is manual.</summary>
    public BillingDetailsCreate? BillingDetails { get; set; }

    /// <summary>Time period that this transaction is for. Set automatically by Paddle for subscription renewals to describe the period that charges are for.</summary>
    public TimePeriod? BillingPeriod { get; set; }

    /// <summary>List of items to charge for. You can charge for items that you've added to your catalog by passing the Paddle ID of an existing price entity, or you can charge for non-catalog items by passing a price object. Non-catalog items can be for existing products, or you can pass a product object as part of your price to charge for a non-catalog product.</summary>
    public required IReadOnlyList<TransactionItemCreate> Items { get; set; }

    /// <summary>Paddle Checkout details for this transaction. You may pass a URL when creating or updating an automatically-collected transaction, or when creating or updating a manually-collected transaction where billing_details.enable_checkout is true.</summary>
    public TransactionCheckoutCreate? Checkout { get; set; }
}

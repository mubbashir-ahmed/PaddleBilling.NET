using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Paddle uses existing customer data to calculate totals. Typically used for logged-in customers.</summary>
public sealed class TransactionPreviewCreatePaddleIds : TransactionPreviewCreate
{
    /// <summary>Supported three-letter ISO 4217 currency code.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    public string? DiscountId { get; set; }

    /// <summary>Represents a discount entity for a custom, non-catalog discount.</summary>
    public DiscountCustom? Discount { get; set; }

    /// <summary>Whether trials should be ignored for transaction preview calculations. By default, recurring items with trials are considered to have a zero charge when previewing. Set to true to disable this.</summary>
    public bool? IgnoreTrials { get; set; }

    /// <summary>List of items to preview charging for. You can preview charging for items that you've added to your catalog by passing the Paddle ID of an existing price entity, or you can preview charging for non-catalog items by passing a price object. Non-catalog items can be for existing products, or you can pass a product object as part of your price to preview charging for a non-catalog product.</summary>
    public required IReadOnlyList<TransactionPreviewItemRequest> Items { get; set; }

    /// <summary>Paddle ID of the customer that this transaction preview is for, prefixed with ctm_.</summary>
    public required string CustomerId { get; set; }

    /// <summary>Paddle ID of the address that this transaction preview is for, prefixed with add_. Requires customer_id.</summary>
    public required string AddressId { get; set; }

    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    public string? BusinessId { get; set; }
}

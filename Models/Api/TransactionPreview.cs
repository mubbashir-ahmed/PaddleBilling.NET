namespace PaddleBilling.NET.Models;

/// <summary>Represents a transaction entity when previewing transactions.</summary>
public sealed class TransactionPreview
{
    /// <summary>Unique Paddle ID for this customer entity, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Unique Paddle ID for this address entity, prefixed with add_.</summary>
    public string? AddressId { get; set; }

    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    public string? BusinessId { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    public string? DiscountId { get; set; }

    /// <summary>IP address for this transaction preview. Send one of address_id, customer_ip_address, or the address object when previewing.</summary>
    public string? CustomerIpAddress { get; set; }

    /// <summary>Represents an address entity when previewing addresses.</summary>
    public AddressPreview? Address { get; set; }

    /// <summary>Whether trials should be ignored for transaction preview calculations. By default, recurring items with trials are considered to have a zero charge when previewing. Set to true to disable this.</summary>
    public bool? IgnoreTrials { get; set; }

    /// <summary>List of items to preview transaction calculations for.</summary>
    public IReadOnlyList<TransactionPreviewItemsItem>? Items { get; set; }

    /// <summary>Calculated totals for a transaction preview, including discounts, tax, and currency conversion. Considered the source of truth for totals on a transaction preview.</summary>
    public TransactionPreviewDetails? Details { get; set; }

    /// <summary>List of available payment methods for Paddle Checkout given the price and location information passed.</summary>
    public IReadOnlyList<TransactionPreviewAvailablePaymentMethodsItem>? AvailablePaymentMethods { get; set; }
}

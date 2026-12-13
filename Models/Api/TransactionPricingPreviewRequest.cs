namespace PaddleBilling.NET.Models;

/// <summary>Request body for <see cref="PaddleBilling.NET.Interfaces.Clients.IPricingPreviewClient.PreviewPricesAsync"/>.</summary>
public sealed class TransactionPricingPreviewRequest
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

    /// <summary>Represents an address entity when previewing addresses.</summary>
    public AddressPreviewCreate? Address { get; set; }

    /// <summary>IP address for this transaction preview. Send one of address_id, customer_ip_address, or the address object when previewing.</summary>
    public string? CustomerIpAddress { get; set; }

    /// <summary>List of items to preview price calculations for.</summary>
    public required IReadOnlyList<TransactionPricingPreviewRequestItemsItem> Items { get; set; }
}

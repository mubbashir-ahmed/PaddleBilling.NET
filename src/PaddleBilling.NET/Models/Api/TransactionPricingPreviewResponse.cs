namespace PaddleBilling.NET.Models;

/// <summary>Prices calculated by <see cref="PaddleBilling.NET.Interfaces.Clients.IPricingPreviewClient.PreviewPricesAsync"/>.</summary>
public sealed class TransactionPricingPreviewResponse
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
    public AddressPreview? Address { get; set; }

    /// <summary>IP address for this transaction preview. Send one of address_id, customer_ip_address, or the address object when previewing.</summary>
    public string? CustomerIpAddress { get; set; }

    /// <summary>Calculated totals for a price preview, including discounts, tax, and currency conversion.</summary>
    public TransactionPricingPreviewDetails? Details { get; set; }

    /// <summary>Payment methods available for this preview, based on the customer's location and currency.</summary>
    public IReadOnlyList<TransactionPricingPreviewResponseAvailablePaymentMethodsItem>? AvailablePaymentMethods { get; set; }
}

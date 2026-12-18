using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How payment is collected. automatic for checkout, manual for invoices.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CollectionMode>))]
public enum CollectionMode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Payment is collected automatically using a checkout initially, then using a payment method on file.</summary>
    [JsonStringEnumMemberName("automatic")]
    Automatic,

    /// <summary>Payment is collected manually. Customers are sent an invoice with payment terms and can make a payment offline or using a checkout. Requires billing_details.</summary>
    [JsonStringEnumMemberName("manual")]
    Manual,
}

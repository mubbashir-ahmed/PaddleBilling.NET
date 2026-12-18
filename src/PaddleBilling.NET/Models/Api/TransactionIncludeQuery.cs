using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Related entities to include with a transaction.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<TransactionIncludeQuery>))]
public enum TransactionIncludeQuery
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Include an object for the address entity related to this transaction. Only included where an address_id is set against the transaction.</summary>
    [JsonStringEnumMemberName("address")]
    Address,

    /// <summary>Include an array of adjustments related to this transaction. Only included where a transaction has adjustments.</summary>
    [JsonStringEnumMemberName("adjustments")]
    Adjustments,

    /// <summary>Include an object that includes totals for all adjustments against this transaction.</summary>
    [JsonStringEnumMemberName("adjustments_totals")]
    AdjustmentsTotals,

    /// <summary>Include an array of available payment methods for this transaction.</summary>
    [JsonStringEnumMemberName("available_payment_methods")]
    AvailablePaymentMethods,

    /// <summary>Include an object for the business entity related to this transaction. Only included where a business_id is set against the transaction.</summary>
    [JsonStringEnumMemberName("business")]
    Business,

    /// <summary>Include an object for the customer entity related to this transaction. Only included where a customer_id is set against the transaction.</summary>
    [JsonStringEnumMemberName("customer")]
    Customer,

    /// <summary>Include an object for the discount entity related to this transaction. Only included where a discount_id is set against the transaction.</summary>
    [JsonStringEnumMemberName("discount")]
    Discount,
}

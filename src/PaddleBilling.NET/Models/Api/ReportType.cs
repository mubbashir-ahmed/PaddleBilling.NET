using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of data in a report. Each value matches one report create type.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportType>))]
public enum ReportType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Adjustments reports contain information about refunds, credits, and chargebacks.</summary>
    [JsonStringEnumMemberName("adjustments")]
    Adjustments,

    /// <summary>Adjustments reports contain information about refunds, credits, and chargebacks. The report is broken down by line item level.</summary>
    [JsonStringEnumMemberName("adjustment_line_items")]
    AdjustmentLineItems,

    /// <summary>Transactions reports contain information about revenue received, past due invoices, draft and issued invoices, and canceled transactions.</summary>
    [JsonStringEnumMemberName("transactions")]
    Transactions,

    /// <summary>Transactions reports contain information about revenue received, past due invoices, draft and issued invoices, and canceled transactions. The report is broken down by line item level.</summary>
    [JsonStringEnumMemberName("transaction_line_items")]
    TransactionLineItems,

    /// <summary>Products and prices reports contain information about your products and prices. May include non-catalog products and prices.</summary>
    [JsonStringEnumMemberName("products_prices")]
    ProductsPrices,

    /// <summary>Discounts reports contain information about your product and checkout discounts.</summary>
    [JsonStringEnumMemberName("discounts")]
    Discounts,

    /// <summary>Balance reports contain information about your account balance activity, including all movements of funds in and out of your balance. Deprecated.</summary>
    [JsonStringEnumMemberName("balance")]
    Balance,

    /// <summary>Payout reconciliation reports contain information about your payout activity, including all transactions and adjustments that make up specific payouts.</summary>
    [JsonStringEnumMemberName("payout_reconciliation")]
    PayoutReconciliation,

    /// <summary>Checkouts reports contain information about your checkouts, including conversion and recovery data for each checkout session.</summary>
    [JsonStringEnumMemberName("checkouts")]
    Checkouts,

    /// <summary>Subscriptions reports contain information about your subscriptions, including status, items, billing cycle, billing dates, and customer location. Reports contain the current state of each subscription.</summary>
    [JsonStringEnumMemberName("subscriptions")]
    Subscriptions,
}

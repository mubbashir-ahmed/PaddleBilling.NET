using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Entity name for a queryable Explore metric. Pass it as the entity when you query. subscriptions isn't available in sandbox, where it's treated as unknown_entity.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<MetricEntity>))]
public enum MetricEntity
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Completed transactions and paid invoices. Measures gross revenue and transaction counts.</summary>
    [JsonStringEnumMemberName("transactions.completed")]
    TransactionsCompleted,

    /// <summary>Refunds issued to customers, excluding chargebacks. Measures refunded amounts and counts.</summary>
    [JsonStringEnumMemberName("adjustments.refunds")]
    AdjustmentsRefunds,

    /// <summary>Chargebacks raised against completed transactions, excluding warnings and reversals.</summary>
    [JsonStringEnumMemberName("adjustments.chargebacks")]
    AdjustmentsChargebacks,

    /// <summary>Checkout sessions. Measures checkout conversion and completed checkouts.</summary>
    [JsonStringEnumMemberName("checkouts")]
    Checkouts,

    /// <summary>Active subscriptions. Measures monthly recurring revenue and MRR growth. Not available in sandbox.</summary>
    [JsonStringEnumMemberName("subscriptions")]
    Subscriptions,
}

using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How Paddle should handle proration calculation for changes made to a subscription or its items. Required when making changes that impact billing. For automatically-collected subscriptions, responses may take longer than usual if a proration billing mode that collects for payment immediately is used.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionUpdateProrationBillingMode>))]
public enum SubscriptionUpdateProrationBillingMode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Paddle calculates the prorated amount for the subscription changes based on the current billing cycle, then creates a transaction to collect immediately.</summary>
    [JsonStringEnumMemberName("prorated_immediately")]
    ProratedImmediately,

    /// <summary>Paddle calculates the prorated amount for the subscription changes based on the current billing cycle, then schedules them to be billed on the next renewal.</summary>
    [JsonStringEnumMemberName("prorated_next_billing_period")]
    ProratedNextBillingPeriod,

    /// <summary>Paddle does not calculate proration for the subscription changes, creating a transaction to collect for the full amount immediately.</summary>
    [JsonStringEnumMemberName("full_immediately")]
    FullImmediately,

    /// <summary>Paddle does not calculate proration for the subscription changes, scheduling for the full amount for the changes to be billed on the next renewal.</summary>
    [JsonStringEnumMemberName("full_next_billing_period")]
    FullNextBillingPeriod,

    /// <summary>Paddle does not bill for the subscription changes.</summary>
    [JsonStringEnumMemberName("do_not_bill")]
    DoNotBill,
}

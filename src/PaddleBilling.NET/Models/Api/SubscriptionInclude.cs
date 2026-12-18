using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="PaddleBilling.NET.Models.Requests.GetSubscriptionQuery.Include"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionInclude>))]
public enum SubscriptionInclude
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Include an object with a preview of the next transaction for this subscription. May include prorated charges that aren't yet billed and one-time charges.</summary>
    [JsonStringEnumMemberName("next_transaction")]
    NextTransaction,

    /// <summary>Include an object with a preview of the recurring transaction for this subscription. This is what the customer can expect to be billed when there are no prorated or one-time charges.</summary>
    [JsonStringEnumMemberName("recurring_transaction_details")]
    RecurringTransactionDetails,
}

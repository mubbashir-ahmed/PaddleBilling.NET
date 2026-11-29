using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SubscriptionInclude.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionInclude>))]
public enum SubscriptionInclude
{
    /// <summary>Include an object with a preview of the next transaction for this subscription. May include prorated charges that aren't yet billed and one-time charges.</summary>
    [JsonStringEnumMemberName("next_transaction")]
    NextTransaction,

    /// <summary>Include an object with a preview of the recurring transaction for this subscription. This is what the customer can expect to be billed when there are no prorated or one-time charges.</summary>
    [JsonStringEnumMemberName("recurring_transaction_details")]
    RecurringTransactionDetails,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Why the entry was created. Only applicable to certain actions; null otherwise.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryReason>))]
public enum SubscriptionHistoryReason
{
    /// <summary>The subscription was a cardless trial and was automatically canceled because no payment method was added. Relates to subscription_canceled actions.</summary>
    [JsonStringEnumMemberName("cardless_trial_ended")]
    CardlessTrialEnded,

    /// <summary>The subscription was canceled because of an issue during import. Relates to subscription_canceled actions.</summary>
    [JsonStringEnumMemberName("import_issue")]
    ImportIssue,

    /// <summary>The subscription was automatically canceled because the customer didn't grant a required consent to continue. Relates to subscription_canceled actions.</summary>
    [JsonStringEnumMemberName("missing_consent")]
    MissingConsent,

    /// <summary>A Paddle user on your account requested that Paddle cancel this subscription. Relates to subscription_canceled actions.</summary>
    [JsonStringEnumMemberName("seller_request")]
    SellerRequest,

    /// <summary>The customer requested that Paddle cancel this subscription. Relates to subscription_canceled actions.</summary>
    [JsonStringEnumMemberName("customer_request")]
    CustomerRequest,

    /// <summary>The subscription was automatically canceled because of a chargeback on one of its transactions. Relates to subscription_canceled actions.</summary>
    [JsonStringEnumMemberName("chargeback")]
    Chargeback,

    /// <summary>The customer exercised their EU statutory right of withdrawal, so the subscription was canceled and its transactions refunded. Relates to subscription_canceled actions.</summary>
    [JsonStringEnumMemberName("eu_withdrawal")]
    EuWithdrawal,
}

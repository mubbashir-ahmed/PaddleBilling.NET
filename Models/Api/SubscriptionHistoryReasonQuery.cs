using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SubscriptionHistoryReasonQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryReasonQuery>))]
public enum SubscriptionHistoryReasonQuery
{
    /// <summary>Return history entries where the reason is cardless_trial_ended.</summary>
    [JsonStringEnumMemberName("cardless_trial_ended")]
    CardlessTrialEnded,

    /// <summary>Return history entries where the reason is import_issue.</summary>
    [JsonStringEnumMemberName("import_issue")]
    ImportIssue,

    /// <summary>Return history entries where the reason is missing_consent.</summary>
    [JsonStringEnumMemberName("missing_consent")]
    MissingConsent,

    /// <summary>Return history entries where the reason is seller_request.</summary>
    [JsonStringEnumMemberName("seller_request")]
    SellerRequest,

    /// <summary>Return history entries where the reason is customer_request.</summary>
    [JsonStringEnumMemberName("customer_request")]
    CustomerRequest,

    /// <summary>Return history entries where the reason is chargeback.</summary>
    [JsonStringEnumMemberName("chargeback")]
    Chargeback,

    /// <summary>Return history entries where the reason is eu_withdrawal.</summary>
    [JsonStringEnumMemberName("eu_withdrawal")]
    EuWithdrawal,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How this adjustment impacts the related transaction.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<AdjustmentActionQuery>))]
public enum AdjustmentActionQuery
{
    /// <summary>Return adjustments where the action is credit. Returned adjustments are credits for some or all the related transaction.</summary>
    [JsonStringEnumMemberName("credit")]
    Credit,

    /// <summary>Return adjustments where the action is refund. Returned adjustments are refunds for some or all the related transaction.</summary>
    [JsonStringEnumMemberName("refund")]
    Refund,

    /// <summary>Return adjustments where the action is chargeback. Returned adjustments are chargebacks for their related transactions.</summary>
    [JsonStringEnumMemberName("chargeback")]
    Chargeback,

    /// <summary>Return adjustments where the action is chargeback_reverse.</summary>
    [JsonStringEnumMemberName("chargeback_reverse")]
    ChargebackReverse,

    /// <summary>Return adjustments where the action is chargeback_warning. Returned adjustments are warnings of upcoming chargebacks for their related transactions.</summary>
    [JsonStringEnumMemberName("chargeback_warning")]
    ChargebackWarning,

    /// <summary>Return adjustments where the action is chargeback_warning_reverse. Returned adjustments are reversals of chargeback warnings for their related transactions.</summary>
    [JsonStringEnumMemberName("chargeback_warning_reverse")]
    ChargebackWarningReverse,

    /// <summary>Return adjustments where the action is credit_reverse.</summary>
    [JsonStringEnumMemberName("credit_reverse")]
    CreditReverse,
}

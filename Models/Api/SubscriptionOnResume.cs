using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How Paddle should set the billing period for the subscription when resuming. If omitted, defaults to start_new_billing_period.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionOnResume>))]
public enum SubscriptionOnResume
{
    /// <summary>When resuming, continue the existing billing period. If the customer resumes before the end date of the existing billing period, there's no immediate charge. If after, an error is returned.</summary>
    [JsonStringEnumMemberName("continue_existing_billing_period")]
    ContinueExistingBillingPeriod,

    /// <summary>When resuming, start a new billing period. The current_billing_period.starts_at date is set to the resume date, and Paddle immediately charges the full amount for the new billing period.</summary>
    [JsonStringEnumMemberName("start_new_billing_period")]
    StartNewBillingPeriod,
}

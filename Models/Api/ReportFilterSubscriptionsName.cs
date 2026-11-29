using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field name to filter by.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportFilterSubscriptionsName>))]
public enum ReportFilterSubscriptionsName
{
    /// <summary>Filter by subscription status. Pass one or more values from the SubscriptionStatusFilter enum.</summary>
    [JsonStringEnumMemberName("subscription_status")]
    SubscriptionStatus,

    /// <summary>Filter by subscription creation date. Pass an RFC 3339 datetime string. Combine two subscription_created_at filters with gte and lt operators to scope reports to a specific date range.</summary>
    [JsonStringEnumMemberName("subscription_created_at")]
    SubscriptionCreatedAt,

    /// <summary>Filter by customer country. Pass an array of strings containing any valid two-letter ISO 3166-1 alpha-2 country code.</summary>
    [JsonStringEnumMemberName("customer_country_code")]
    CustomerCountryCode,

    /// <summary>Filter by the change scheduled on a subscription. Pass one or more values from the SubscriptionScheduledChangeActionFilter enum.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_action")]
    SubscriptionScheduledChangeAction,
}

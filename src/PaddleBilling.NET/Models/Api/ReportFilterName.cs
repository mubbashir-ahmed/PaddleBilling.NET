using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field a report filter applies to. Which names are valid depends on the report type.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportFilterName>))]
public enum ReportFilterName
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Filter by adjustment action. Pass an array of strings containing any valid value for the action field against an adjustment.</summary>
    [JsonStringEnumMemberName("action")]
    Action,

    /// <summary>Filter by transaction or adjustment currency. Pass an array of strings containing any valid supported three-letter ISO 4217 currency code.</summary>
    [JsonStringEnumMemberName("currency_code")]
    CurrencyCode,

    /// <summary>Filter by transaction or adjustment status. Pass an array of strings containing any valid value for the status field against a transaction or an adjustment.</summary>
    [JsonStringEnumMemberName("status")]
    Status,

    /// <summary>Filter by transaction or adjustment updated date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("updated_at")]
    UpdatedAt,

    /// <summary>Filter by collection mode. Pass an array of strings containing any valid value for the collection_mode field against a transaction.</summary>
    [JsonStringEnumMemberName("collection_mode")]
    CollectionMode,

    /// <summary>Filter by transaction origin. Pass an array of strings containing any valid value for the origin field against a transaction.</summary>
    [JsonStringEnumMemberName("origin")]
    Origin,

    /// <summary>Filter by product status. Pass an array of strings containing any valid value for the status field against a product.</summary>
    [JsonStringEnumMemberName("product_status")]
    ProductStatus,

    /// <summary>Filter by price status. Pass an array of strings containing any valid value for the status field against a price.</summary>
    [JsonStringEnumMemberName("price_status")]
    PriceStatus,

    /// <summary>Filter by product type. Pass an array of strings containing any valid value for the type field against a product.</summary>
    [JsonStringEnumMemberName("product_type")]
    ProductType,

    /// <summary>Filter by price type. Pass an array of strings containing any valid value for the type field against a price.</summary>
    [JsonStringEnumMemberName("price_type")]
    PriceType,

    /// <summary>Filter by product updated_at date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("product_updated_at")]
    ProductUpdatedAt,

    /// <summary>Filter by price updated_at date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("price_updated_at")]
    PriceUpdatedAt,

    /// <summary>Filter by discount type. Pass an array of strings containing any valid value for the type field against a discount.</summary>
    [JsonStringEnumMemberName("type")]
    Type,

    /// <summary>Filter by remittance reference. Pass an array with one string containing a remittance reference.</summary>
    [JsonStringEnumMemberName("remittance_reference")]
    RemittanceReference,

    /// <summary>Filter by transaction updated date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("transaction_updated_at")]
    TransactionUpdatedAt,

    /// <summary>Filter by the date the balance movement occurred. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("balance_movement_date")]
    BalanceMovementDate,

    /// <summary>Filter by balance movement type. Pass one or more values from the BalanceMovementType enum.</summary>
    [JsonStringEnumMemberName("balance_movement_type")]
    BalanceMovementType,

    /// <summary>Filter by checkout creation date. Pass an RFC 3339 datetime string. Combine two checkout_created_at filters with gte and lt operators to scope reports to a specific date range.</summary>
    [JsonStringEnumMemberName("checkout_created_at")]
    CheckoutCreatedAt,

    /// <summary>Filter by customer country. Pass an array of strings containing any valid two-letter ISO 3166-1 alpha-2 country code.</summary>
    [JsonStringEnumMemberName("customer_country_code")]
    CustomerCountryCode,

    /// <summary>Filter by subscription status. Pass one or more values from the SubscriptionStatusFilter enum.</summary>
    [JsonStringEnumMemberName("subscription_status")]
    SubscriptionStatus,

    /// <summary>Filter by subscription creation date. Pass an RFC 3339 datetime string. Combine two subscription_created_at filters with gte and lt operators to scope reports to a specific date range.</summary>
    [JsonStringEnumMemberName("subscription_created_at")]
    SubscriptionCreatedAt,

    /// <summary>Filter by the change scheduled on a subscription. Pass one or more values from the SubscriptionScheduledChangeActionFilter enum.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_action")]
    SubscriptionScheduledChangeAction,
}

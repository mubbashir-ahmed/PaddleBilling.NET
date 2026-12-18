namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_currency_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionCurrencyUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionCurrencyUpdatedAction? Action { get; set; }

    /// <summary>Updated three-letter ISO 4217 currency code for the currency on this subscription. This is what the currency was changed to.</summary>
    public CurrencyCode? CurrencyCode { get; set; }
}

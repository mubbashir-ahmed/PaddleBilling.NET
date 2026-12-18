using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>
/// Details specific to a <see cref="SubscriptionHistory"/> entry. The concrete type depends on the entry's
/// <c>action</c>, for example <see cref="SubscriptionHistoryDetailSubscriptionCanceled"/> for <c>subscription_canceled</c>.
/// Use pattern matching to read it. Actions this SDK version does not know come back as
/// <see cref="UnknownSubscriptionHistoryDetail"/>.
/// </summary>
[JsonConverter(typeof(SubscriptionHistoryDetailJsonConverter))]
public abstract class SubscriptionHistoryDetail
{
    private protected SubscriptionHistoryDetail()
    {
    }
}

/// <summary>A history detail whose <c>action</c> this SDK version does not recognize.</summary>
public sealed class UnknownSubscriptionHistoryDetail : SubscriptionHistoryDetail
{
    internal UnknownSubscriptionHistoryDetail(string? action, JsonElement raw)
    {
        Action = action;
        Raw = raw;
    }

    /// <summary>The <c>action</c> Paddle sent, when present.</summary>
    public string? Action { get; }

    /// <summary>The unparsed detail object.</summary>
    public JsonElement Raw { get; }
}

/// <summary>Reads a <see cref="SubscriptionHistoryDetail"/> by its <c>action</c> property.</summary>
public sealed class SubscriptionHistoryDetailJsonConverter : JsonConverter<SubscriptionHistoryDetail>
{
    private static readonly Dictionary<string, Type> Types = new(StringComparer.Ordinal)
    {
        ["subscription_activated"] = typeof(SubscriptionHistoryDetailSubscriptionActivated),
        ["subscription_address_updated"] = typeof(SubscriptionHistoryDetailSubscriptionAddressUpdated),
        ["subscription_billing_cycle_updated"] = typeof(SubscriptionHistoryDetailSubscriptionBillingCycleUpdated),
        ["subscription_billing_date_updated"] = typeof(SubscriptionHistoryDetailSubscriptionBillingDateUpdated),
        ["subscription_billing_details_updated"] = typeof(SubscriptionHistoryDetailSubscriptionBillingDetailsUpdated),
        ["subscription_business_added"] = typeof(SubscriptionHistoryDetailSubscriptionBusinessAdded),
        ["subscription_business_removed"] = typeof(SubscriptionHistoryDetailSubscriptionBusinessRemoved),
        ["subscription_business_updated"] = typeof(SubscriptionHistoryDetailSubscriptionBusinessUpdated),
        ["subscription_canceled"] = typeof(SubscriptionHistoryDetailSubscriptionCanceled),
        ["subscription_collection_mode_updated"] = typeof(SubscriptionHistoryDetailSubscriptionCollectionModeUpdated),
        ["subscription_consent_requirement_granted"] = typeof(SubscriptionHistoryDetailSubscriptionConsentRequirementGranted),
        ["subscription_created"] = typeof(SubscriptionHistoryDetailSubscriptionCreated),
        ["subscription_currency_updated"] = typeof(SubscriptionHistoryDetailSubscriptionCurrencyUpdated),
        ["subscription_custom_data_updated"] = typeof(SubscriptionHistoryDetailSubscriptionCustomDataUpdated),
        ["subscription_customer_updated"] = typeof(SubscriptionHistoryDetailSubscriptionCustomerUpdated),
        ["subscription_discount_added"] = typeof(SubscriptionHistoryDetailSubscriptionDiscountAdded),
        ["subscription_discount_expired"] = typeof(SubscriptionHistoryDetailSubscriptionDiscountExpired),
        ["subscription_discount_removed"] = typeof(SubscriptionHistoryDetailSubscriptionDiscountRemoved),
        ["subscription_item_added"] = typeof(SubscriptionHistoryDetailSubscriptionItemAdded),
        ["subscription_item_quantity_updated"] = typeof(SubscriptionHistoryDetailSubscriptionItemQuantityUpdated),
        ["subscription_item_removed"] = typeof(SubscriptionHistoryDetailSubscriptionItemRemoved),
        ["subscription_one_off_charge_applied"] = typeof(SubscriptionHistoryDetailSubscriptionOneOffChargeApplied),
        ["subscription_past_due"] = typeof(SubscriptionHistoryDetailSubscriptionPastDue),
        ["subscription_paused"] = typeof(SubscriptionHistoryDetailSubscriptionPaused),
        ["subscription_payment_attempted"] = typeof(SubscriptionHistoryDetailSubscriptionPaymentAttempted),
        ["subscription_payment_method_added"] = typeof(SubscriptionHistoryDetailSubscriptionPaymentMethodAdded),
        ["subscription_payment_method_removed"] = typeof(SubscriptionHistoryDetailSubscriptionPaymentMethodRemoved),
        ["subscription_payment_method_updated"] = typeof(SubscriptionHistoryDetailSubscriptionPaymentMethodUpdated),
        ["subscription_renewed"] = typeof(SubscriptionHistoryDetailSubscriptionRenewed),
        ["subscription_resumed"] = typeof(SubscriptionHistoryDetailSubscriptionResumed),
        ["subscription_scheduled_change_added"] = typeof(SubscriptionHistoryDetailSubscriptionScheduledChangeAdded),
        ["subscription_scheduled_change_removed"] = typeof(SubscriptionHistoryDetailSubscriptionScheduledChangeRemoved),
        ["subscription_scheduled_change_updated"] = typeof(SubscriptionHistoryDetailSubscriptionScheduledChangeUpdated),
    };

    /// <inheritdoc />
    public override SubscriptionHistoryDetail? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        string? action = null;
        if (root.ValueKind == JsonValueKind.Object &&
            root.TryGetProperty("action", out var actionElement) &&
            actionElement.ValueKind == JsonValueKind.String)
        {
            action = actionElement.GetString();
        }

        if (action is not null && Types.TryGetValue(action, out var type))
        {
            return (SubscriptionHistoryDetail?)root.Deserialize(type, options);
        }

        return new UnknownSubscriptionHistoryDetail(action, root.Clone());
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, SubscriptionHistoryDetail value, JsonSerializerOptions options)
    {
        if (value is UnknownSubscriptionHistoryDetail unknown)
        {
            unknown.Raw.WriteTo(writer);
            return;
        }

        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}

using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Used to filter subscription history entries by action type.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryActionQuery>))]
public enum SubscriptionHistoryActionQuery
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Return history entries where the action is subscription_activated. The subscription's status became active.</summary>
    [JsonStringEnumMemberName("subscription_activated")]
    SubscriptionActivated,

    /// <summary>Return history entries where the action is subscription_address_updated. The address on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_address_updated")]
    SubscriptionAddressUpdated,

    /// <summary>Return history entries where the action is subscription_billing_cycle_updated. The billing cycle that sets how often the subscription renews was changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_cycle_updated")]
    SubscriptionBillingCycleUpdated,

    /// <summary>Return history entries where the action is subscription_billing_date_updated. The date the subscription next renews was changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_date_updated")]
    SubscriptionBillingDateUpdated,

    /// <summary>Return history entries where the action is subscription_billing_details_updated. The billing details for the subscription's invoices were changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_details_updated")]
    SubscriptionBillingDetailsUpdated,

    /// <summary>Return history entries where the action is subscription_business_added. A business was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_business_added")]
    SubscriptionBusinessAdded,

    /// <summary>Return history entries where the action is subscription_business_removed. The business was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_business_removed")]
    SubscriptionBusinessRemoved,

    /// <summary>Return history entries where the action is subscription_business_updated. The business on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_business_updated")]
    SubscriptionBusinessUpdated,

    /// <summary>Return history entries where the action is subscription_canceled. The subscription's status became canceled.</summary>
    [JsonStringEnumMemberName("subscription_canceled")]
    SubscriptionCanceled,

    /// <summary>Return history entries where the action is subscription_collection_mode_updated. How the subscription is collected, automatically or manually, was changed.</summary>
    [JsonStringEnumMemberName("subscription_collection_mode_updated")]
    SubscriptionCollectionModeUpdated,

    /// <summary>Return history entries where the action is subscription_consent_requirement_granted. A consent requirement on the subscription was granted.</summary>
    [JsonStringEnumMemberName("subscription_consent_requirement_granted")]
    SubscriptionConsentRequirementGranted,

    /// <summary>Return history entries where the action is subscription_created. The subscription was created.</summary>
    [JsonStringEnumMemberName("subscription_created")]
    SubscriptionCreated,

    /// <summary>Return history entries where the action is subscription_currency_updated. The currency the subscription is billed in was changed.</summary>
    [JsonStringEnumMemberName("subscription_currency_updated")]
    SubscriptionCurrencyUpdated,

    /// <summary>Return history entries where the action is subscription_custom_data_updated. The custom data on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_custom_data_updated")]
    SubscriptionCustomDataUpdated,

    /// <summary>Return history entries where the action is subscription_customer_updated. The customer the subscription belongs to was changed.</summary>
    [JsonStringEnumMemberName("subscription_customer_updated")]
    SubscriptionCustomerUpdated,

    /// <summary>Return history entries where the action is subscription_discount_added. A discount was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_discount_added")]
    SubscriptionDiscountAdded,

    /// <summary>Return history entries where the action is subscription_discount_expired. A discount on the subscription reached its end date and expired.</summary>
    [JsonStringEnumMemberName("subscription_discount_expired")]
    SubscriptionDiscountExpired,

    /// <summary>Return history entries where the action is subscription_discount_removed. A discount was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_discount_removed")]
    SubscriptionDiscountRemoved,

    /// <summary>Return history entries where the action is subscription_item_added. An item was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_item_added")]
    SubscriptionItemAdded,

    /// <summary>Return history entries where the action is subscription_item_quantity_updated. The quantity of an item on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_item_quantity_updated")]
    SubscriptionItemQuantityUpdated,

    /// <summary>Return history entries where the action is subscription_item_removed. An item was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_item_removed")]
    SubscriptionItemRemoved,

    /// <summary>Return history entries where the action is subscription_one_off_charge_applied. A one-time charge was applied to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_one_off_charge_applied")]
    SubscriptionOneOffChargeApplied,

    /// <summary>Return history entries where the action is subscription_past_due. The subscription's status became past_due after a payment failed.</summary>
    [JsonStringEnumMemberName("subscription_past_due")]
    SubscriptionPastDue,

    /// <summary>Return history entries where the action is subscription_paused. The subscription's status became paused.</summary>
    [JsonStringEnumMemberName("subscription_paused")]
    SubscriptionPaused,

    /// <summary>Return history entries where the action is subscription_payment_attempted. A payment for a change to the subscription was attempted and failed.</summary>
    [JsonStringEnumMemberName("subscription_payment_attempted")]
    SubscriptionPaymentAttempted,

    /// <summary>Return history entries where the action is subscription_payment_method_added. A payment method was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_added")]
    SubscriptionPaymentMethodAdded,

    /// <summary>Return history entries where the action is subscription_payment_method_removed. A payment method was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_removed")]
    SubscriptionPaymentMethodRemoved,

    /// <summary>Return history entries where the action is subscription_payment_method_updated. The payment method on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_updated")]
    SubscriptionPaymentMethodUpdated,

    /// <summary>Return history entries where the action is subscription_renewed. The subscription renewed for a new billing period.</summary>
    [JsonStringEnumMemberName("subscription_renewed")]
    SubscriptionRenewed,

    /// <summary>Return history entries where the action is subscription_resumed. The subscription's status became active after being paused.</summary>
    [JsonStringEnumMemberName("subscription_resumed")]
    SubscriptionResumed,

    /// <summary>Return history entries where the action is subscription_scheduled_change_added. A scheduled change was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_added")]
    SubscriptionScheduledChangeAdded,

    /// <summary>Return history entries where the action is subscription_scheduled_change_removed. A scheduled change was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_removed")]
    SubscriptionScheduledChangeRemoved,

    /// <summary>Return history entries where the action is subscription_scheduled_change_updated. A scheduled change on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_updated")]
    SubscriptionScheduledChangeUpdated,
}

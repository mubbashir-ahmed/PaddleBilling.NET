using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this subscription. Set automatically by Paddle. Use the pause subscription or cancel subscription operations to change.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<StatusSubscription>))]
public enum StatusSubscription
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Subscription is active. Paddle is billing for this subscription and related transactions aren't past due.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Subscription is canceled. Automatically set by Paddle when a subscription is canceled. When a subscription is set to cancel on the next billing period, a scheduled change for the cancellation is created. The subscription status moves to canceled when the scheduled change takes effect.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,

    /// <summary>Subscription has an overdue payment. Automatically set by Paddle when payment fails for an automatically-collected transaction, or when a manually-collected transaction (an invoice) isn't paid 24 hours after its due date.</summary>
    [JsonStringEnumMemberName("past_due")]
    PastDue,

    /// <summary>Subscription is paused. Automatically set by Paddle when a subscription is paused. When a subscription is set to pause on the next billing period, a scheduled change for the pause is created. The subscription status moves to paused when the scheduled change takes effect.</summary>
    [JsonStringEnumMemberName("paused")]
    Paused,

    /// <summary>Subscription is in trial.</summary>
    [JsonStringEnumMemberName("trialing")]
    Trialing,
}

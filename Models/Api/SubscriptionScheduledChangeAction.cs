using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Kind of change that's scheduled to be applied to this subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionScheduledChangeAction>))]
public enum SubscriptionScheduledChangeAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Subscription is scheduled to cancel. Its status changes to canceled on the effective_at date.</summary>
    [JsonStringEnumMemberName("cancel")]
    Cancel,

    /// <summary>Subscription is scheduled to pause. Its status changes to paused on the effective_at date.</summary>
    [JsonStringEnumMemberName("pause")]
    Pause,

    /// <summary>Subscription is scheduled to resume. Its status changes to active on the effective_at date.</summary>
    [JsonStringEnumMemberName("resume")]
    Resume,
}

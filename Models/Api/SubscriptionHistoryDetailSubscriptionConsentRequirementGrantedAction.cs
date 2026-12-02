using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionConsentRequirementGrantedAction>))]
public enum SubscriptionHistoryDetailSubscriptionConsentRequirementGrantedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A consent requirement on the subscription was granted.</summary>
    [JsonStringEnumMemberName("subscription_consent_requirement_granted")]
    SubscriptionConsentRequirementGranted,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionConsentRequirementGrantedAction>))]
public enum SubscriptionHistoryDetailSubscriptionConsentRequirementGrantedAction
{
    /// <summary>A consent requirement on the subscription was granted.</summary>
    [JsonStringEnumMemberName("subscription_consent_requirement_granted")]
    SubscriptionConsentRequirementGranted,
}

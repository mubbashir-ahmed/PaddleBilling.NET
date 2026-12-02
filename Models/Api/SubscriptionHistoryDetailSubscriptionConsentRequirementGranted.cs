namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_consent_requirement_granted actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionConsentRequirementGranted : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionConsentRequirementGrantedAction? Action { get; set; }

    /// <summary>Details about the consent requirement that was granted.</summary>
    public SubscriptionConsentRequirement? ConsentRequirement { get; set; }
}

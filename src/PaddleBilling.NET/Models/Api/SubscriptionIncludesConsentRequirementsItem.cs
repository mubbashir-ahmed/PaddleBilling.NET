namespace PaddleBilling.NET.Models;

/// <summary>Represents a specific condition under which explicit customer consent is, or was, mandated for a subscription renewal.</summary>
public sealed class SubscriptionIncludesConsentRequirementsItem
{
    /// <summary>Unique Paddle ID for this subscription consent requirement entity, prefixed with subconreq_.</summary>
    public string? Id { get; set; }

    /// <summary>Type of consent required for successful renewal.</summary>
    public SubscriptionConsentRequirementType? Requirement { get; set; }

    /// <summary>Status of this consent requirement.</summary>
    public SubscriptionConsentRequirementStatus? Status { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Period during which consent for this subscription can be granted. null if there is no next_billed_at or the consent requirement does not apply to the current billing period.</summary>
    public TimePeriod? ConsentPeriod { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? GrantedAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? VoidedAt { get; set; }
}

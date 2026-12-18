namespace PaddleBilling.NET.Models;

/// <summary>Represents a verification step entity.</summary>
public sealed class VerificationStepsItem
{
    /// <summary>Unique Paddle ID for this verification step entity, prefixed with slrvrfstp_.</summary>
    public string? Id { get; set; }

    /// <summary>Key of the verification step.</summary>
    public VerificationStepKey? Key { get; set; }

    /// <summary>Status of the verification step. Steps are created as pending initially, then move through in_progress and in_review states as Paddle processes each step.</summary>
    public VerificationStepStatus? Status { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}

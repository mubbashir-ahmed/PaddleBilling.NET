namespace PaddleBilling.NET.Models;

/// <summary>Represents a verification entity.</summary>
public sealed class Verification
{
    /// <summary>Unique Paddle ID for this verification entity, prefixed with slrvrf_.</summary>
    public string? Id { get; set; }

    /// <summary>Overall status of the verification, derived from the status of its steps. pending until the first step exists.</summary>
    public VerificationStatus? Status { get; set; }

    /// <summary>Type of verification. An account has at most one onboarding verification.</summary>
    public VerificationType? VerificationType { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Verification steps that make up this verification.</summary>
    public IReadOnlyList<VerificationStepsItem>? Steps { get; set; }
}

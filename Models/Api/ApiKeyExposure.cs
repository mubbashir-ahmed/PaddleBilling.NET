namespace PaddleBilling.NET.Models;

/// <summary>An API key exposure, as sent in the <c>api_key_exposure.created</c> webhook.</summary>
public sealed class ApiKeyExposure
{
    /// <summary>Unique Paddle ID for this API key exposure entity, prefixed with apkexp_.</summary>
    public string? Id { get; set; }

    /// <summary>Paddle ID of the exposed API key, prefixed with apikey_.</summary>
    public string? ApiKeyId { get; set; }

    /// <summary>Risk level of this exposure.</summary>
    public ApiKeyExposureRiskLevel? RiskLevel { get; set; }

    /// <summary>Action performed by Paddle as a result of this exposure.</summary>
    public ApiKeyExposureAction? ActionTaken { get; set; }

    /// <summary>Source of this exposure.</summary>
    public ApiKeyExposureSource? Source { get; set; }

    /// <summary>A unique URL or reference pointing to the source of the exposure. When source is github, a URL to the location of the exposure.</summary>
    public string? Reference { get; set; }

    /// <summary>Additional details about this exposure.</summary>
    public string? Description { get; set; }

    /// <summary>RFC 3339 datetime string of when this API key exposure was found. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }
}

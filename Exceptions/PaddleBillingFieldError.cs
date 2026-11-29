using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// A single field error from a Paddle <c>400</c> validation response.
/// </summary>
public sealed class PaddleBillingFieldError
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingFieldError"/> class.</summary>
    public PaddleBillingFieldError(string? field, string? message)
    {
        Field = field;
        Message = message;
    }

    /// <summary>JSON pointer or field name Paddle rejected.</summary>
    public string? Field { get; }

    /// <summary>Human-readable reason the field was rejected.</summary>
    public string? Message { get; }
}

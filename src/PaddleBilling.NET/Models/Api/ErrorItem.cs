namespace PaddleBilling.NET.Models;

/// <summary>A field-level validation error from Paddle.</summary>
public sealed class ErrorItem
{
    /// <summary>Field where validation error occurred.</summary>
    public string? Field { get; set; }

    /// <summary>Information about how the field failed validation.</summary>
    public string? Message { get; set; }
}

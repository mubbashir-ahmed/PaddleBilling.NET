namespace PaddleBilling.NET.Models;

/// <summary>An error occurred. Check the type, code, and detail in the returned error object for more information. Validation errors include an array of errors with information about which fields failed validation.</summary>
public sealed class ErrorResponse
{
    /// <summary>Represents an error.</summary>
    public ApiError? Error { get; set; }

    /// <summary>Information about this response.</summary>
    public Meta? Meta { get; set; }
}

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="ApiError.Errors"/>.</summary>
public sealed class ApiErrorErrorsItem
{
    /// <summary>Field where validation error occurred.</summary>
    public string? Field { get; set; }

    /// <summary>Information about how the field failed validation.</summary>
    public string? Message { get; set; }
}

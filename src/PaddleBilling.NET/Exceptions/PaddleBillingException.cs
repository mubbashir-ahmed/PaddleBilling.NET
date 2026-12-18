namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Base exception for every error originating in the Paddle Billing SDK.
/// </summary>
public class PaddleBillingException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingException"/> class.</summary>
    public PaddleBillingException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    public PaddleBillingException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public PaddleBillingException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

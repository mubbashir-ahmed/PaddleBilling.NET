namespace PaddleBilling.NET.Configurations;

/// <summary>
/// Which Paddle Billing environment the SDK calls.
/// </summary>
public enum PaddleBillingEnvironment
{
    /// <summary>Live payments. Base address <c>https://api.paddle.com/</c>.</summary>
    Live,

    /// <summary>Sandbox. Base address <c>https://sandbox-api.paddle.com/</c>.</summary>
    Sandbox,
}

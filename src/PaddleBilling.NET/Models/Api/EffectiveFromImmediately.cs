using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="SubscriptionResumeImmediately.EffectiveFrom"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<EffectiveFromImmediately>))]
public enum EffectiveFromImmediately
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Takes effect immediately. For automatically-collected subscriptions, responses may take longer than usual while a payment attempt is processed.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,
}

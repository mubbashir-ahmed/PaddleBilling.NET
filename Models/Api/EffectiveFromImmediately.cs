using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>EffectiveFromImmediately.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<EffectiveFromImmediately>))]
public enum EffectiveFromImmediately
{
    /// <summary>Takes effect immediately. For automatically-collected subscriptions, responses may take longer than usual while a payment attempt is processed.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,
}

using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>When to resume a paused subscription.</summary>
/// <remarks>Assign one of the derived types: <see cref="SubscriptionResumeOnDate"/>, <see cref="SubscriptionResumeImmediately"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(SubscriptionResumeOnDate))]
[JsonDerivedType(typeof(SubscriptionResumeImmediately))]
public abstract class SubscriptionResume
{
    private protected SubscriptionResume()
    {
    }
}

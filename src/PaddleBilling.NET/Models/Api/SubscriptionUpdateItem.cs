using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item on a subscription, when updating it or previewing an update.</summary>
/// <remarks>Assign one of the derived types: <see cref="SubscriptionUpdateItemWithPriceId"/>, <see cref="SubscriptionItemCreateWithPrice"/>, <see cref="SubscriptionItemCreateWithPriceAndProduct"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(SubscriptionUpdateItemWithPriceId))]
[JsonDerivedType(typeof(SubscriptionItemCreateWithPrice))]
[JsonDerivedType(typeof(SubscriptionItemCreateWithPriceAndProduct))]
public abstract class SubscriptionUpdateItem
{
    private protected SubscriptionUpdateItem()
    {
    }
}

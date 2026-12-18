using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>A one-time charge to bill on a subscription.</summary>
/// <remarks>Assign one of the derived types: <see cref="SubscriptionItemCreateWithPriceIdModel"/>, <see cref="SubscriptionChargeCreateWithPriceModel"/>, <see cref="SubscriptionChargeCreateWithPriceAndProductModel"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(SubscriptionItemCreateWithPriceIdModel))]
[JsonDerivedType(typeof(SubscriptionChargeCreateWithPriceModel))]
[JsonDerivedType(typeof(SubscriptionChargeCreateWithPriceAndProductModel))]
public abstract class SubscriptionChargeItem
{
    private protected SubscriptionChargeItem()
    {
    }
}

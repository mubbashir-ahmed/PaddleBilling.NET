using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item to charge for on a transaction, when creating or updating it.</summary>
/// <remarks>Assign one of the derived types: <see cref="TransactionItemCreateWithPriceId"/>, <see cref="TransactionItemCreateWithPrice"/>, <see cref="TransactionItemCreateWithPriceAndProduct"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(TransactionItemCreateWithPriceId))]
[JsonDerivedType(typeof(TransactionItemCreateWithPrice))]
[JsonDerivedType(typeof(TransactionItemCreateWithPriceAndProduct))]
public abstract class TransactionItemCreate
{
    private protected TransactionItemCreate()
    {
    }
}

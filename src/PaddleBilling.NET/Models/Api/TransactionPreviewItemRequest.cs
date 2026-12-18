using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item to preview charging for.</summary>
/// <remarks>Assign one of the derived types: <see cref="TransactionPreviewItemWithPriceIdRequest"/>, <see cref="TransactionPreviewItemWithPriceRequest"/>, <see cref="TransactionPreviewItemWithPriceAndProductRequest"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(TransactionPreviewItemWithPriceIdRequest))]
[JsonDerivedType(typeof(TransactionPreviewItemWithPriceRequest))]
[JsonDerivedType(typeof(TransactionPreviewItemWithPriceAndProductRequest))]
public abstract class TransactionPreviewItemRequest
{
    private protected TransactionPreviewItemRequest()
    {
    }
}

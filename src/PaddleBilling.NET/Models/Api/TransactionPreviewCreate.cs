using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>A transaction preview request. Pick the variant that matches how you identify where the customer is.</summary>
/// <remarks>Assign one of the derived types: <see cref="TransactionPreviewCreateWithoutAddress"/>, <see cref="TransactionPreviewCreateAddress"/>, <see cref="TransactionPreviewCreateIpAddress"/>, <see cref="TransactionPreviewCreatePaddleIds"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(TransactionPreviewCreateWithoutAddress))]
[JsonDerivedType(typeof(TransactionPreviewCreateAddress))]
[JsonDerivedType(typeof(TransactionPreviewCreateIpAddress))]
[JsonDerivedType(typeof(TransactionPreviewCreatePaddleIds))]
public abstract class TransactionPreviewCreate
{
    private protected TransactionPreviewCreate()
    {
    }
}

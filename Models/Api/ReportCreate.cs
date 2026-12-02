using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>A report request. Each derived type is one report type with its own filters.</summary>
/// <remarks>Assign one of the derived types: <see cref="ReportAdjustmentsCreateModel"/>, <see cref="ReportTransactionsCreateModel"/>, <see cref="ReportProductsPricesCreateModel"/>, <see cref="ReportDiscountsCreateModel"/>, <see cref="ReportBalanceCreateModel"/>, <see cref="ReportPayoutReconciliationCreateModel"/>, <see cref="ReportCheckoutsCreateModel"/>, <see cref="ReportSubscriptionsCreateModel"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(ReportAdjustmentsCreateModel))]
[JsonDerivedType(typeof(ReportTransactionsCreateModel))]
[JsonDerivedType(typeof(ReportProductsPricesCreateModel))]
[JsonDerivedType(typeof(ReportDiscountsCreateModel))]
[JsonDerivedType(typeof(ReportBalanceCreateModel))]
[JsonDerivedType(typeof(ReportPayoutReconciliationCreateModel))]
[JsonDerivedType(typeof(ReportCheckoutsCreateModel))]
[JsonDerivedType(typeof(ReportSubscriptionsCreateModel))]
public abstract class ReportCreate
{
    private protected ReportCreate()
    {
    }
}

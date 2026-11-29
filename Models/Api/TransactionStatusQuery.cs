using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>TransactionStatusQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<TransactionStatusQuery>))]
public enum TransactionStatusQuery
{
    /// <summary>Return transactions where the status is draft. Returned transactions are missing required fields.</summary>
    [JsonStringEnumMemberName("draft")]
    Draft,

    /// <summary>Return transactions where the status is ready. Returned transactions have all of the required fields to be marked as billed or completed.</summary>
    [JsonStringEnumMemberName("ready")]
    Ready,

    /// <summary>Return transactions where the status is billed. Returned transactions are considered legal records and cannot be updated, only canceled.</summary>
    [JsonStringEnumMemberName("billed")]
    Billed,

    /// <summary>Return transactions where the status is paid. Returned transactions are fully paid, but have not yet been fully processed internally.</summary>
    [JsonStringEnumMemberName("paid")]
    Paid,

    /// <summary>Return transactions where the status is completed. Returned transactions are fully paid and processed.</summary>
    [JsonStringEnumMemberName("completed")]
    Completed,

    /// <summary>Return transactions where the status is canceled. Returned transactions have been canceled and are no longer due.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,

    /// <summary>Return transactions where the status is past_due. Returned transactions are past due, meaning payment failed for automatically-collected transactions or no payment was received 24 hours after the due date for manually-collected transactions.</summary>
    [JsonStringEnumMemberName("past_due")]
    PastDue,
}

using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this transaction. You may set a transaction to billed or canceled, other statuses are set automatically by Paddle. Automatically-collected transactions may return completed if payment is captured successfully, or past_due if payment failed.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<TransactionStatusCreate>))]
public enum TransactionStatusCreate
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Transaction is missing required fields. Typically the first stage of a checkout before customer details are captured.</summary>
    [JsonStringEnumMemberName("draft")]
    Draft,

    /// <summary>Transaction has all of the required fields to be marked as billed or completed.</summary>
    [JsonStringEnumMemberName("ready")]
    Ready,

    /// <summary>Transaction has been updated to billed. Billed transactions get an invoice number and are considered a legal record. They cannot be updated, only canceled. Typically used as part of an invoice workflow.</summary>
    [JsonStringEnumMemberName("billed")]
    Billed,

    /// <summary>Transaction is fully paid, but has not yet been processed internally.</summary>
    [JsonStringEnumMemberName("paid")]
    Paid,

    /// <summary>Transaction is fully paid and processed.</summary>
    [JsonStringEnumMemberName("completed")]
    Completed,

    /// <summary>Transaction has been updated to canceled. If an invoice, it's no longer due.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,

    /// <summary>Transaction is past due. Occurs for automatically-collected transactions when the related subscription is in dunning, and for manually-collected transactions when no payment has been received 24 hours after the due date.</summary>
    [JsonStringEnumMemberName("past_due")]
    PastDue,
}

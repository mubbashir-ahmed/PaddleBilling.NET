using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a subscription history entry.</summary>
public sealed class SubscriptionHistory
{
    /// <summary>Unique Paddle ID for this subscription history entry, prefixed with subhis_.</summary>
    public string? Id { get; set; }

    /// <summary>Unique Paddle ID for this subscription history group, prefixed with subhisgrp_. History entries that occurred as part of the same request share the same group ID.</summary>
    public string? GroupId { get; set; }

    /// <summary>Paddle ID of the subscription that this history entry relates to, prefixed with sub_.</summary>
    public string? SubscriptionId { get; set; }

    /// <summary>RFC 3339 datetime string of when the entry happened.</summary>
    public DateTimeOffset? OccurredAt { get; set; }

    /// <summary>Where the entry originated from.</summary>
    public ActionSource? Source { get; set; }

    /// <summary>Details about the actor that performed the action that created this entry.</summary>
    public Actor? Actor { get; set; }

    /// <summary>Why the entry was created. Only applicable to certain actions; null otherwise.</summary>
    public SubscriptionHistoryReason? Reason { get; set; }

    /// <summary>Details specific to the action. Pattern-match on the concrete type, such as <see cref="SubscriptionHistoryDetailSubscriptionCanceled"/>.</summary>
    public SubscriptionHistoryDetail? Detail { get; set; }
}

using System.Text.Json;

namespace PaddleBilling.NET.Models;

/// <summary>
/// A simulation entity. A single-event simulation sends one webhook with <see cref="Payload"/>;
/// a scenario simulation plays every event for a subscription lifecycle flow, configured by <see cref="Config"/>.
/// </summary>
public sealed class Simulation
{
    /// <summary>Unique Paddle ID for this simulation, prefixed with ntfsim_.</summary>
    public string? Id { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public Status? Status { get; set; }

    /// <summary>Paddle ID of the notification setting where this simulation is sent, prefixed with ntfset_.</summary>
    public string? NotificationSettingId { get; set; }

    /// <summary>Name of this simulation.</summary>
    public string? Name { get; set; }

    /// <summary>
    /// What this simulation sends: an event type such as <c>subscription.created</c> for a single-event simulation
    /// (see <see cref="EventTypeName"/>), or a scenario such as <c>subscription_creation</c>
    /// (see <see cref="SimulationScenarioEventsType"/>).
    /// </summary>
    public string? Type { get; set; }

    /// <summary>Webhook payload for a single-event simulation. null for scenarios.</summary>
    public JsonElement? Payload { get; set; }

    /// <summary>Configuration for a scenario simulation. null for single-event simulations.</summary>
    public SimulationScenarioConfig? Config { get; set; }

    /// <summary>RFC 3339 datetime string of when this simulation last ran.</summary>
    public DateTimeOffset? LastRunAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}

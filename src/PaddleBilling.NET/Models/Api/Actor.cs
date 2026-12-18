namespace PaddleBilling.NET.Models;

/// <summary>Details about the actor that performed an action.</summary>
public sealed class Actor
{
    /// <summary>The type of actor that performed this action.</summary>
    public ActorType? Type { get; set; }

    /// <summary>The ID of the actor in relation to the type. null where the type of actor doesn't have an ID.</summary>
    public string? Id { get; set; }
}

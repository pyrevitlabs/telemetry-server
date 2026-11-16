using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telemetry.Api.Domain.Models;

/// <summary>Daily Revit event aggregate.</summary>
[Table("event_usage_daily")]
public sealed class EventUsageDaily
{
    /// <summary>Technical identifier.</summary>
    [Key]
    public Guid Id { get; init; }

    /// <summary>UTC day represented by the aggregate.</summary>
    public DateTime DateUtc { get; init; }

    /// <summary>User associated with the event.</summary>
    [MaxLength(100)]
    public required string Username { get; init; }

    /// <summary>Revit event type.</summary>
    [MaxLength(100)]
    public required string EventType { get; init; }

    /// <summary>Revit version.</summary>
    [MaxLength(100)]
    public required string RevitVersion { get; init; }

    /// <summary>Total events.</summary>
    public long EventCount { get; init; }

    /// <summary>Cancelled events.</summary>
    public long CancelCount { get; init; }

    /// <summary>Latest event timestamp in UTC.</summary>
    public DateTime LastEventUtc { get; init; }
}
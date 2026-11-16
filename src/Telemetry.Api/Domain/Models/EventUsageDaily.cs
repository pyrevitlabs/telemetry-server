using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telemetry.Api.Domain.Models;

[Table("event_usage_daily")]
public sealed class EventUsageDaily
{
    [Key]
    public Guid Id { get; init; }

    public DateTime DateUtc { get; init; }

    [MaxLength(100)]
    public required string Username { get; init; }

    [MaxLength(100)]
    public required string EventType { get; init; }

    [MaxLength(100)]
    public required string RevitVersion { get; init; }

    public long EventCount { get; init; }
    public long CancelCount { get; init; }
    public DateTime LastEventUtc { get; init; }
}

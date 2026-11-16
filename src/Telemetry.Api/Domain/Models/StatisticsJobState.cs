using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telemetry.Api.Domain.Models;

/// <summary>Persistent state of one statistics processing period.</summary>
[Table("statistics_job_state")]
public sealed class StatisticsJobState
{
    /// <summary>Technical identifier.</summary>
    [Key]
    public Guid Id { get; init; }

    /// <summary>Statistics category.</summary>
    [MaxLength(100)]
    public required string StatisticsType { get; init; }

    /// <summary>UTC day being processed.</summary>
    public DateTime DateUtc { get; init; }

    /// <summary>Current processing status.</summary>
    [MaxLength(50)]
    public required string Status { get; init; }

    /// <summary>Processing start time in UTC.</summary>
    public DateTime StartedUtc { get; init; }
    /// <summary>Processing completion time in UTC.</summary>
    public DateTime? CompletedUtc { get; init; }

    /// <summary>Version of the aggregation algorithm.</summary>
    [MaxLength(50)]
    public required string AlgorithmVersion { get; init; }

    /// <summary>Error information when processing fails.</summary>
    [MaxLength(4000)]
    public string? Error { get; init; }
}

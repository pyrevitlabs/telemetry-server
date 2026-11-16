using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telemetry.Api.Domain.Models;

[Table("statistics_job_state")]
public sealed class StatisticsJobState
{
    [Key]
    public Guid Id { get; init; }

    [MaxLength(100)]
    public required string StatisticsType { get; init; }

    public DateTime DateUtc { get; init; }

    [MaxLength(50)]
    public required string Status { get; init; }

    public DateTime StartedUtc { get; init; }
    public DateTime? CompletedUtc { get; init; }

    [MaxLength(50)]
    public required string AlgorithmVersion { get; init; }

    [MaxLength(4000)]
    public string? Error { get; init; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telemetry.Api.Domain.Models;

[Table("command_usage_daily")]
public sealed class CommandUsageDaily
{
    [Key]
    public Guid Id { get; init; }

    public DateTime DateUtc { get; init; }

    [MaxLength(100)]
    public required string Username { get; init; }

    [MaxLength(250)]
    public required string ExtensionId { get; init; }

    [MaxLength(500)]
    public required string CommandId { get; init; }

    [MaxLength(250)]
    public required string CommandName { get; init; }

    [MaxLength(100)]
    public required string RevitVersion { get; init; }

    public long ExecutionCount { get; init; }
    public long SuccessCount { get; init; }
    public long ErrorCount { get; init; }
    public long CancelCount { get; init; }
    public long UnknownCount { get; init; }
    public DateTime LastExecutionUtc { get; init; }
}

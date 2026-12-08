using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Telemetry.Api.Domain.Models;

/// <summary>Daily command execution aggregate.</summary>
[Table("command_usage_daily")]
public sealed class CommandUsageDaily
{
    /// <summary>Technical identifier.</summary>
    [Key]
    public Guid Id { get; init; }

    /// <summary>UTC day represented by the aggregate.</summary>
    public DateTime DateUtc { get; init; }

    /// <summary>User who executed the command.</summary>
    [MaxLength(100)]
    public required string Username { get; init; }

    /// <summary>Extension identifier.</summary>
    [MaxLength(250)]
    public required string ExtensionId { get; init; }

    /// <summary>Stable command identifier.</summary>
    [MaxLength(500)]
    public required string CommandId { get; init; }

    /// <summary>Display name of the command.</summary>
    [MaxLength(250)]
    public required string CommandName { get; init; }

    /// <summary>Revit version.</summary>
    [MaxLength(100)]
    public required string RevitVersion { get; init; }

    /// <summary>Total executions.</summary>
    public long ExecutionCount { get; init; }

    /// <summary>Successful executions.</summary>
    public long SuccessCount { get; init; }

    /// <summary>Failed executions.</summary>
    public long ErrorCount { get; init; }

    /// <summary>Number of scripts that exited through SystemExit.</summary>
    public long SystemExitCount { get; init; }

    /// <summary>Executions with unknown or deferred results.</summary>
    public long UnknownCount { get; init; }

    /// <summary>Latest execution timestamp in UTC.</summary>
    public DateTime LastExecutionUtc { get; init; }
}
using System.Text.Json.Serialization;

namespace Telemetry.Api.Application.DTOs;

/// <summary>
/// Filters used when querying aggregated statistics.
/// </summary>
public sealed class StatisticsQueryFilter
{
    /// <summary>Inclusive start date in UTC.</summary>
    public DateTime? FromUtc { get; init; }

    /// <summary>Inclusive end date in UTC.</summary>
    public DateTime? ToUtc { get; init; }

    /// <summary>Optional extension identifier.</summary>
    public string? ExtensionId { get; init; }

    /// <summary>Optional command identifier.</summary>
    public string? CommandId { get; init; }

    /// <summary>Optional Revit event type.</summary>
    public string? EventType { get; init; }

    /// <summary>Optional Revit version.</summary>
    public string? RevitVersion { get; init; }

    /// <summary>Optional user name.</summary>
    public string? Username { get; init; }
}

/// <summary>
/// Ranked statistic value.
/// </summary>
public sealed class StatisticsValueDto
{
    /// <summary>Value represented by the row.</summary>
    public required string Key { get; init; }

    /// <summary>Display name for values that have a label distinct from their key.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DisplayName { get; init; }

    /// <summary>Total count for the value.</summary>
    public long Count { get; init; }

    /// <summary>Number of distinct users for the value.</summary>
    public long UniqueUsers { get; init; }
}

/// <summary>
/// Daily statistic trend value.
/// </summary>
public sealed class StatisticsTrendDto
{
    /// <summary>UTC date represented by the row.</summary>
    public DateTime DateUtc { get; init; }

    /// <summary>Total count for the date.</summary>
    public long Count { get; init; }

    /// <summary>Number of distinct users for the date.</summary>
    public long UniqueUsers { get; init; }
}

/// <summary>
/// Aggregated command execution results.
/// </summary>
public sealed class CommandResultStatisticsDto
{
    /// <summary>Number of successful executions.</summary>
    public long SuccessCount { get; init; }

    /// <summary>Number of failed executions.</summary>
    public long ErrorCount { get; init; }

    /// <summary>Number of scripts that exited through SystemExit.</summary>
    public long SystemExitCount { get; init; }

    /// <summary>Number of executions with an unknown or deferred result.</summary>
    public long UnknownCount { get; init; }
}

/// <summary>
/// Aggregated statistics for a Revit event type.
/// </summary>
public sealed class EventStatisticsDto
{
    /// <summary>Revit event type.</summary>
    public required string EventType { get; init; }

    /// <summary>Total number of events.</summary>
    public long EventCount { get; init; }

    /// <summary>Number of cancelled events.</summary>
    public long CancelCount { get; init; }

    /// <summary>Number of distinct users for the event type.</summary>
    public long UniqueUsers { get; init; }

    /// <summary>Latest event timestamp in UTC for the event type.</summary>
    public DateTime? LastActivityUtc { get; init; }
}

/// <summary>Period-wide command and event overview.</summary>
public sealed class StatisticsOverviewDto
{
    /// <summary>Total command executions in the selected period.</summary>
    public long TotalCommandExecutions { get; init; }
    /// <summary>Distinct command users in the selected period.</summary>
    public long ActiveUsers { get; init; }
    /// <summary>Distinct extensions in the selected period.</summary>
    public long ActiveExtensions { get; init; }
    /// <summary>Distinct stable commands in the selected period.</summary>
    public long UniqueCommands { get; init; }
    /// <summary>Successful command executions.</summary>
    public long SuccessCount { get; init; }
    /// <summary>Failed command executions.</summary>
    public long ErrorCount { get; init; }
    /// <summary>Number of scripts that exited through SystemExit.</summary>
    public long SystemExitCount { get; init; }
    /// <summary>Command executions with unknown or deferred results.</summary>
    public long UnknownCount { get; init; }
    /// <summary>Total Revit events in the selected period.</summary>
    public long TotalEvents { get; init; }
    /// <summary>Distinct event users in the selected period.</summary>
    public long ActiveEventUsers { get; init; }
}

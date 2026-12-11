namespace Telemetry.Api.Application.DTOs;

/// <summary>
/// Server-side paging, search and sorting options for ranking queries.
/// </summary>
public sealed class StatisticsPagingQuery
{
    /// <summary>Default page size.</summary>
    public const int DefaultPageSize = 20;

    /// <summary>Maximum page size.</summary>
    public const int MaxPageSize = 100;

    private int _page = 1;
    private int _pageSize = DefaultPageSize;

    /// <summary>One-based page number. Values below 1 are treated as 1.</summary>
    public int Page
    {
        get => _page;
        set => _page = Math.Max(value, 1);
    }

    /// <summary>Page size clamped to the range 1-100.</summary>
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }

    /// <summary>Case-insensitive search text.</summary>
    public string? Search { get; set; }

    /// <summary>
    /// Sort field: executions, uniqueUsers, successRate, lastActivity, name or id.
    /// Defaults to executions.
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>Sort direction: asc or desc.</summary>
    public string? SortDir { get; set; }
}

/// <summary>
/// One page of a server-side filtered and sorted result.
/// </summary>
/// <typeparam name="T">Item type.</typeparam>
public sealed class PagedResultDto<T>
{
    /// <summary>Items of the requested page.</summary>
    public required IReadOnlyCollection<T> Items { get; init; }

    /// <summary>Total number of items after filtering and before paging.</summary>
    public long TotalCount { get; init; }

    /// <summary>One-based page number.</summary>
    public int Page { get; init; }

    /// <summary>Applied page size.</summary>
    public int PageSize { get; init; }
}

/// <summary>Extension usage ranking row.</summary>
public class ExtensionRankingDto
{
    /// <summary>Extension identifier.</summary>
    public required string ExtensionId { get; init; }

    /// <summary>Total command executions.</summary>
    public long ExecutionCount { get; init; }

    /// <summary>Distinct users.</summary>
    public long UniqueUsers { get; init; }

    /// <summary>Distinct commands.</summary>
    public long UniqueCommands { get; init; }

    /// <summary>Successful executions.</summary>
    public long SuccessCount { get; init; }

    /// <summary>Failed executions.</summary>
    public long ErrorCount { get; init; }

    /// <summary>Success percentage 0-100: success / (success + error). Zero when there are neither.</summary>
    public double SuccessRate { get; init; }

    /// <summary>Latest activity timestamp in UTC.</summary>
    public DateTime LastActivityUtc { get; init; }
}

/// <summary>Command usage ranking row.</summary>
public class CommandRankingDto
{
    /// <summary>Stable command identifier.</summary>
    public required string CommandId { get; init; }

    /// <summary>Latest known command display name.</summary>
    public required string CommandName { get; init; }

    /// <summary>Latest known extension identifier.</summary>
    public required string ExtensionId { get; init; }

    /// <summary>Total executions.</summary>
    public long ExecutionCount { get; init; }

    /// <summary>Distinct users.</summary>
    public long UniqueUsers { get; init; }

    /// <summary>Successful executions.</summary>
    public long SuccessCount { get; init; }

    /// <summary>Failed executions.</summary>
    public long ErrorCount { get; init; }

    /// <summary>Number of scripts that exited through SystemExit.</summary>
    public long SystemExitCount { get; init; }

    /// <summary>Executions with unknown or deferred results.</summary>
    public long UnknownCount { get; init; }

    /// <summary>Success percentage 0-100: success / (success + error). Zero when there are neither.</summary>
    public double SuccessRate { get; init; }

    /// <summary>Latest activity timestamp in UTC.</summary>
    public DateTime LastActivityUtc { get; init; }
}

/// <summary>User activity ranking row.</summary>
public class UserRankingDto
{
    /// <summary>User name.</summary>
    public required string Username { get; init; }

    /// <summary>Total command executions.</summary>
    public long ExecutionCount { get; init; }

    /// <summary>Distinct extensions used.</summary>
    public long UniqueExtensions { get; init; }

    /// <summary>Distinct commands used.</summary>
    public long UniqueCommands { get; init; }

    /// <summary>Latest activity timestamp in UTC.</summary>
    public DateTime LastActivityUtc { get; init; }
}

/// <summary>Revit version usage breakdown row.</summary>
public sealed class RevitVersionStatisticsDto
{
    /// <summary>Revit version.</summary>
    public required string RevitVersion { get; init; }

    /// <summary>Total command executions.</summary>
    public long Count { get; init; }

    /// <summary>Distinct users.</summary>
    public long UniqueUsers { get; init; }
}

/// <summary>Detailed extension statistics.</summary>
public sealed class ExtensionDetailDto : ExtensionRankingDto
{
    /// <summary>Most-used commands of the extension (up to 10).</summary>
    public IReadOnlyCollection<CommandRankingDto> TopCommands { get; init; } = [];

    /// <summary>Most active users of the extension (up to 10).</summary>
    public IReadOnlyCollection<StatisticsValueDto> TopUsers { get; init; } = [];

    /// <summary>Revit version distribution.</summary>
    public IReadOnlyCollection<RevitVersionStatisticsDto> RevitVersions { get; init; } = [];

    /// <summary>Command result counters.</summary>
    public CommandResultStatisticsDto Results { get; init; } = new();

    /// <summary>Daily command execution trend.</summary>
    public IReadOnlyCollection<StatisticsTrendDto> Trend { get; init; } = [];
}

/// <summary>Detailed command statistics.</summary>
public sealed class CommandDetailDto : CommandRankingDto
{
    /// <summary>Command result counters.</summary>
    public CommandResultStatisticsDto Results { get; init; } = new();

    /// <summary>Most active users of the command (up to 10).</summary>
    public IReadOnlyCollection<StatisticsValueDto> TopUsers { get; init; } = [];

    /// <summary>Revit version distribution.</summary>
    public IReadOnlyCollection<RevitVersionStatisticsDto> RevitVersions { get; init; } = [];

    /// <summary>Daily command execution trend.</summary>
    public IReadOnlyCollection<StatisticsTrendDto> Trend { get; init; } = [];
}

/// <summary>Detailed user statistics.</summary>
public sealed class UserDetailDto : UserRankingDto
{
    /// <summary>Most-used extensions of the user (up to 10).</summary>
    public IReadOnlyCollection<StatisticsValueDto> TopExtensions { get; init; } = [];

    /// <summary>Most-used commands of the user (up to 10).</summary>
    public IReadOnlyCollection<StatisticsValueDto> TopCommands { get; init; } = [];

    /// <summary>Revit version distribution.</summary>
    public IReadOnlyCollection<RevitVersionStatisticsDto> RevitVersions { get; init; } = [];

    /// <summary>Daily command execution trend.</summary>
    public IReadOnlyCollection<StatisticsTrendDto> Trend { get; init; } = [];
}

/// <summary>Distinct values available for UI filters.</summary>
public sealed class StatisticsFilterOptionsDto
{
    /// <summary>Known Revit versions.</summary>
    public IReadOnlyCollection<string> RevitVersions { get; init; } = [];

    /// <summary>Known extension identifiers.</summary>
    public IReadOnlyCollection<string> ExtensionIds { get; init; } = [];

    /// <summary>Known Revit event types.</summary>
    public IReadOnlyCollection<string> EventTypes { get; init; } = [];
}

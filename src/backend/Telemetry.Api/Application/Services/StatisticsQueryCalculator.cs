using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Services;

/// <summary>
/// Computes rankings, details and trends from already filtered daily aggregates.
/// Distinct user counts are always calculated from distinct user names, never summed across days.
/// </summary>
public static class StatisticsQueryCalculator
{
    /// <summary>Maximum number of related entities in detail responses.</summary>
    public const int RelatedLimit = 10;

    private const string ExecutionsKey = "executions";

    /// <summary>Calculates exact period-wide KPI values.</summary>
    public static StatisticsOverviewDto Overview(
        IReadOnlyCollection<CommandUsageDaily> commands,
        IReadOnlyCollection<EventUsageDaily> events)
    {
        return new StatisticsOverviewDto
        {
            TotalCommandExecutions = commands.Sum(item => item.ExecutionCount),
            ActiveUsers = commands.Select(item => item.Username).Distinct().LongCount(),
            ActiveExtensions = commands.Select(item => item.ExtensionId).Distinct().LongCount(),
            UniqueCommands = commands.Select(item => item.CommandId).Distinct().LongCount(),
            SuccessCount = commands.Sum(item => item.SuccessCount),
            ErrorCount = commands.Sum(item => item.ErrorCount),
            SystemExitCount = commands.Sum(item => item.SystemExitCount),
            UnknownCount = commands.Sum(item => item.UnknownCount),
            TotalEvents = events.Sum(item => item.EventCount),
            ActiveEventUsers = events.Select(item => item.Username).Distinct().LongCount()
        };
    }

    /// <summary>Calculates success percentage (0-100). Only successful and failed executions are included.</summary>
    public static double SuccessRate(long successCount, long errorCount)
    {
        long total = successCount + errorCount;
        return total <= 0 ? 0 : successCount * 100d / total;
    }

    /// <summary>Calculates daily command execution totals.</summary>
    public static IReadOnlyCollection<StatisticsTrendDto> CommandTrend(IEnumerable<CommandUsageDaily> commands)
    {
        return commands
            .GroupBy(item => item.DateUtc)
            .Select(group => new StatisticsTrendDto
            {
                DateUtc = group.Key,
                Count = group.Sum(item => item.ExecutionCount),
                UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
            })
            .OrderBy(item => item.DateUtc)
            .ToArray();
    }

    /// <summary>Calculates daily event totals.</summary>
    public static IReadOnlyCollection<StatisticsTrendDto> EventTrend(IEnumerable<EventUsageDaily> events)
    {
        return events
            .GroupBy(item => item.DateUtc)
            .Select(group => new StatisticsTrendDto
            {
                DateUtc = group.Key,
                Count = group.Sum(item => item.EventCount),
                UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
            })
            .OrderBy(item => item.DateUtc)
            .ToArray();
    }

    /// <summary>Calculates command result counters.</summary>
    public static CommandResultStatisticsDto Results(IEnumerable<CommandUsageDaily> commands)
    {
        long success = 0, error = 0, systemExit = 0, unknown = 0;
        foreach (CommandUsageDaily item in commands)
        {
            success += item.SuccessCount;
            error += item.ErrorCount;
            systemExit += item.SystemExitCount;
            unknown += item.UnknownCount;
        }

        return new CommandResultStatisticsDto
        {
            SuccessCount = success, ErrorCount = error, SystemExitCount = systemExit, UnknownCount = unknown
        };
    }

    /// <summary>Calculates per-event-type statistics including the last activity timestamp.</summary>
    public static IReadOnlyCollection<EventStatisticsDto> Events(IEnumerable<EventUsageDaily> events)
    {
        return events
            .GroupBy(item => item.EventType)
            .Select(group => new EventStatisticsDto
            {
                EventType = group.Key,
                EventCount = group.Sum(item => item.EventCount),
                CancelCount = group.Sum(item => item.CancelCount),
                UniqueUsers = group.Select(item => item.Username).Distinct().LongCount(),
                LastActivityUtc = group.Max(item => item.LastEventUtc)
            })
            .OrderByDescending(item => item.EventCount)
            .ThenBy(item => item.EventType, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>Calculates the Revit version distribution of command executions.</summary>
    public static IReadOnlyCollection<RevitVersionStatisticsDto> RevitVersions(IEnumerable<CommandUsageDaily> commands)
    {
        return commands
            .GroupBy(item => item.RevitVersion)
            .Select(group => new RevitVersionStatisticsDto
            {
                RevitVersion = group.Key,
                Count = group.Sum(item => item.ExecutionCount),
                UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
            })
            .OrderByDescending(item => item.Count)
            .ThenBy(item => item.RevitVersion, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>Calculates the Revit version distribution of events.</summary>
    public static IReadOnlyCollection<RevitVersionStatisticsDto> EventRevitVersions(IEnumerable<EventUsageDaily> events)
    {
        return events
            .GroupBy(item => item.RevitVersion)
            .Select(group => new RevitVersionStatisticsDto
            {
                RevitVersion = group.Key,
                Count = group.Sum(item => item.EventCount),
                UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
            })
            .OrderByDescending(item => item.Count)
            .ThenBy(item => item.RevitVersion, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>Calculates distinct values for UI filters.</summary>
    public static StatisticsFilterOptionsDto FilterOptions(
        IEnumerable<CommandUsageDaily> commands,
        IEnumerable<EventUsageDaily> events)
    {
        CommandUsageDaily[] commandItems = commands.ToArray();
        EventUsageDaily[] eventItems = events.ToArray();
        return new StatisticsFilterOptionsDto
        {
            RevitVersions = commandItems.Select(item => item.RevitVersion)
                .Concat(eventItems.Select(item => item.RevitVersion))
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Distinct()
                .Order(StringComparer.OrdinalIgnoreCase)
                .ToArray(),
            ExtensionIds = commandItems.Select(item => item.ExtensionId)
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Distinct()
                .Order(StringComparer.OrdinalIgnoreCase)
                .ToArray(),
            EventTypes = eventItems.Select(item => item.EventType)
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Distinct()
                .Order(StringComparer.OrdinalIgnoreCase)
                .ToArray()
        };
    }

    /// <summary>Calculates a page of extension rankings.</summary>
    public static PagedResultDto<ExtensionRankingDto> Extensions(
        IEnumerable<CommandUsageDaily> commands,
        StatisticsPagingQuery? paging)
    {
        IEnumerable<ExtensionRankingDto> rows = commands
            .GroupBy(item => item.ExtensionId)
            .Select(group => ExtensionRanking(group.Key, group.ToArray()));

        Dictionary<string, Func<ExtensionRankingDto, object>> selectors = new(StringComparer.OrdinalIgnoreCase)
        {
            [ExecutionsKey] = item => item.ExecutionCount,
            ["count"] = item => item.ExecutionCount,
            ["executionCount"] = item => item.ExecutionCount,
            ["uniqueUsers"] = item => item.UniqueUsers,
            ["uniqueCommands"] = item => item.UniqueCommands,
            ["successRate"] = item => item.SuccessRate,
            ["lastActivity"] = item => item.LastActivityUtc,
            ["lastActivityUtc"] = item => item.LastActivityUtc,
            ["name"] = item => item.ExtensionId,
            ["id"] = item => item.ExtensionId,
            ["extensionId"] = item => item.ExtensionId
        };

        return Paginate(rows, paging, item => [item.ExtensionId], selectors, item => item.ExtensionId);
    }

    /// <summary>Calculates a page of command rankings.</summary>
    public static PagedResultDto<CommandRankingDto> Commands(
        IEnumerable<CommandUsageDaily> commands,
        StatisticsPagingQuery? paging)
    {
        IEnumerable<CommandRankingDto> rows = commands
            .GroupBy(item => item.CommandId)
            .Select(group => CommandRanking(group.Key, group.ToArray()));

        return Paginate(rows, paging, item => [item.CommandId, item.CommandName], CommandSelectors(),
            item => item.CommandId);
    }

    /// <summary>Calculates a page of user rankings.</summary>
    public static PagedResultDto<UserRankingDto> Users(
        IEnumerable<CommandUsageDaily> commands,
        StatisticsPagingQuery? paging)
    {
        IEnumerable<UserRankingDto> rows = commands
            .GroupBy(item => item.Username)
            .Select(group => UserRanking(group.Key, group.ToArray()));

        Dictionary<string, Func<UserRankingDto, object>> selectors = new(StringComparer.OrdinalIgnoreCase)
        {
            [ExecutionsKey] = item => item.ExecutionCount,
            ["count"] = item => item.ExecutionCount,
            ["executionCount"] = item => item.ExecutionCount,
            ["uniqueExtensions"] = item => item.UniqueExtensions,
            ["uniqueCommands"] = item => item.UniqueCommands,
            ["lastActivity"] = item => item.LastActivityUtc,
            ["lastActivityUtc"] = item => item.LastActivityUtc,
            ["name"] = item => item.Username,
            ["id"] = item => item.Username,
            ["username"] = item => item.Username
        };

        return Paginate(rows, paging, item => [item.Username], selectors, item => item.Username);
    }

    /// <summary>
    /// Calculates extension details from rows already filtered by the global filters.
    /// Returns null when the extension has no rows.
    /// </summary>
    public static ExtensionDetailDto? ExtensionDetail(string extensionId, IEnumerable<CommandUsageDaily> commands)
    {
        CommandUsageDaily[] rows = commands
            .Where(item => string.Equals(item.ExtensionId, extensionId, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        if (rows.Length == 0)
        {
            return null;
        }

        ExtensionRankingDto ranking = ExtensionRanking(rows[0].ExtensionId, rows);
        return new ExtensionDetailDto
        {
            ExtensionId = ranking.ExtensionId,
            ExecutionCount = ranking.ExecutionCount,
            UniqueUsers = ranking.UniqueUsers,
            UniqueCommands = ranking.UniqueCommands,
            SuccessCount = ranking.SuccessCount,
            ErrorCount = ranking.ErrorCount,
            SuccessRate = ranking.SuccessRate,
            LastActivityUtc = ranking.LastActivityUtc,
            TopCommands = rows
                .GroupBy(item => item.CommandId)
                .Select(group => CommandRanking(group.Key, group.ToArray()))
                .OrderByDescending(item => item.ExecutionCount)
                .ThenBy(item => item.CommandId, StringComparer.OrdinalIgnoreCase)
                .Take(RelatedLimit)
                .ToArray(),
            TopUsers = TopValues(rows, item => item.Username),
            RevitVersions = RevitVersions(rows),
            Results = Results(rows),
            Trend = CommandTrend(rows)
        };
    }

    /// <summary>
    /// Calculates command details from rows already filtered by the global filters.
    /// Returns null when the command has no rows.
    /// </summary>
    public static CommandDetailDto? CommandDetail(string commandId, IEnumerable<CommandUsageDaily> commands)
    {
        CommandUsageDaily[] rows = commands
            .Where(item => string.Equals(item.CommandId, commandId, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        if (rows.Length == 0)
        {
            return null;
        }

        CommandRankingDto ranking = CommandRanking(rows[0].CommandId, rows);
        return new CommandDetailDto
        {
            CommandId = ranking.CommandId,
            CommandName = ranking.CommandName,
            ExtensionId = ranking.ExtensionId,
            ExecutionCount = ranking.ExecutionCount,
            UniqueUsers = ranking.UniqueUsers,
            SuccessCount = ranking.SuccessCount,
            ErrorCount = ranking.ErrorCount,
            SystemExitCount = ranking.SystemExitCount,
            UnknownCount = ranking.UnknownCount,
            SuccessRate = ranking.SuccessRate,
            LastActivityUtc = ranking.LastActivityUtc,
            Results = Results(rows),
            TopUsers = TopValues(rows, item => item.Username),
            RevitVersions = RevitVersions(rows),
            Trend = CommandTrend(rows)
        };
    }

    /// <summary>
    /// Calculates user details from rows already filtered by the global filters.
    /// Returns null when the user has no rows.
    /// </summary>
    public static UserDetailDto? UserDetail(string username, IEnumerable<CommandUsageDaily> commands)
    {
        string normalizedUsername = StatisticsUsername.Normalize(username);
        CommandUsageDaily[] rows = commands
            .Where(item => item.Username == normalizedUsername)
            .ToArray();
        if (rows.Length == 0)
        {
            return null;
        }

        UserRankingDto ranking = UserRanking(rows[0].Username, rows);
        return new UserDetailDto
        {
            Username = ranking.Username,
            ExecutionCount = ranking.ExecutionCount,
            UniqueExtensions = ranking.UniqueExtensions,
            UniqueCommands = ranking.UniqueCommands,
            LastActivityUtc = ranking.LastActivityUtc,
            TopExtensions = TopValues(rows, item => item.ExtensionId),
            TopCommands = TopValues(rows, item => item.CommandId,
                group => group.MaxBy(item => item.LastExecutionUtc)?.CommandName),
            RevitVersions = RevitVersions(rows),
            Trend = CommandTrend(rows)
        };
    }

    private static ExtensionRankingDto ExtensionRanking(string extensionId, IReadOnlyCollection<CommandUsageDaily> rows)
    {
        long success = rows.Sum(item => item.SuccessCount);
        long error = rows.Sum(item => item.ErrorCount);
        return new ExtensionRankingDto
        {
            ExtensionId = extensionId,
            ExecutionCount = rows.Sum(item => item.ExecutionCount),
            UniqueUsers = rows.Select(item => item.Username).Distinct().LongCount(),
            UniqueCommands = rows.Select(item => item.CommandId).Distinct().LongCount(),
            SuccessCount = success,
            ErrorCount = error,
            SuccessRate = SuccessRate(success, error),
            LastActivityUtc = rows.Max(item => item.LastExecutionUtc)
        };
    }

    private static CommandRankingDto CommandRanking(string commandId, IReadOnlyCollection<CommandUsageDaily> rows)
    {
        CommandUsageDaily latest = rows.MaxBy(item => item.LastExecutionUtc)!;
        long success = rows.Sum(item => item.SuccessCount);
        long error = rows.Sum(item => item.ErrorCount);
        return new CommandRankingDto
        {
            CommandId = commandId,
            CommandName = latest.CommandName,
            ExtensionId = latest.ExtensionId,
            ExecutionCount = rows.Sum(item => item.ExecutionCount),
            UniqueUsers = rows.Select(item => item.Username).Distinct().LongCount(),
            SuccessCount = success,
            ErrorCount = error,
            SystemExitCount = rows.Sum(item => item.SystemExitCount),
            UnknownCount = rows.Sum(item => item.UnknownCount),
            SuccessRate = SuccessRate(success, error),
            LastActivityUtc = latest.LastExecutionUtc
        };
    }

    private static UserRankingDto UserRanking(string username, IReadOnlyCollection<CommandUsageDaily> rows)
    {
        return new UserRankingDto
        {
            Username = username,
            ExecutionCount = rows.Sum(item => item.ExecutionCount),
            UniqueExtensions = rows.Select(item => item.ExtensionId).Distinct().LongCount(),
            UniqueCommands = rows.Select(item => item.CommandId).Distinct().LongCount(),
            LastActivityUtc = rows.Max(item => item.LastExecutionUtc)
        };
    }

    private static IReadOnlyCollection<StatisticsValueDto> TopValues(
        IEnumerable<CommandUsageDaily> rows,
        Func<CommandUsageDaily, string> key,
        Func<IGrouping<string, CommandUsageDaily>, string?>? displayName = null)
    {
        return rows
            .GroupBy(key)
            .Select(group => new StatisticsValueDto
            {
                Key = group.Key,
                DisplayName = displayName?.Invoke(group),
                Count = group.Sum(item => item.ExecutionCount),
                UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
            })
            .OrderByDescending(item => item.Count)
            .ThenBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .Take(RelatedLimit)
            .ToArray();
    }

    private static Dictionary<string, Func<CommandRankingDto, object>> CommandSelectors()
    {
        return new Dictionary<string, Func<CommandRankingDto, object>>(StringComparer.OrdinalIgnoreCase)
        {
            [ExecutionsKey] = item => item.ExecutionCount,
            ["count"] = item => item.ExecutionCount,
            ["executionCount"] = item => item.ExecutionCount,
            ["uniqueUsers"] = item => item.UniqueUsers,
            ["successRate"] = item => item.SuccessRate,
            ["lastActivity"] = item => item.LastActivityUtc,
            ["lastActivityUtc"] = item => item.LastActivityUtc,
            ["name"] = item => item.CommandName,
            ["commandName"] = item => item.CommandName,
            ["id"] = item => item.CommandId,
            ["commandId"] = item => item.CommandId
        };
    }

    private static PagedResultDto<T> Paginate<T>(
        IEnumerable<T> source,
        StatisticsPagingQuery? paging,
        Func<T, string[]> searchable,
        Dictionary<string, Func<T, object>> selectors,
        Func<T, string> tieBreaker)
    {
        paging ??= new StatisticsPagingQuery();

        string? search = paging.Search?.Trim();
        IEnumerable<T> filtered = source;
        if (!string.IsNullOrEmpty(search))
        {
            filtered = filtered.Where(item => searchable(item).Any(value =>
                value.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        string sortBy = string.IsNullOrWhiteSpace(paging.SortBy) ? ExecutionsKey : paging.SortBy.Trim();
        if (!selectors.TryGetValue(sortBy, out Func<T, object>? selector))
        {
            sortBy = ExecutionsKey;
            selector = selectors[ExecutionsKey];
        }

        bool textSort = sortBy.Equals("name", StringComparison.OrdinalIgnoreCase)
                        || sortBy.Equals("id", StringComparison.OrdinalIgnoreCase)
                        || sortBy.EndsWith("Name", StringComparison.OrdinalIgnoreCase)
                        || sortBy.EndsWith("Id", StringComparison.OrdinalIgnoreCase)
                        || sortBy.Equals("username", StringComparison.OrdinalIgnoreCase);
        bool descending = paging.SortDir?.Trim().ToLowerInvariant() switch
        {
            "asc" => false,
            "desc" => true,
            _ => !textSort
        };

        T[] sorted = (descending
                ? filtered.OrderByDescending(selector, SortKeyComparer.Instance)
                : filtered.OrderBy(selector, SortKeyComparer.Instance))
            .ThenBy(tieBreaker, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        long offset = (long) (paging.Page - 1) * paging.PageSize;
        T[] items = offset >= sorted.Length
            ? []
            : sorted.Skip((int) offset).Take(paging.PageSize).ToArray();

        return new PagedResultDto<T>
        {
            Items = items, TotalCount = sorted.Length, Page = paging.Page, PageSize = paging.PageSize
        };
    }

    private sealed class SortKeyComparer : IComparer<object>
    {
        public static readonly SortKeyComparer Instance = new();

        public int Compare(object? x, object? y)
        {
            return (x, y) switch
            {
                (string left, string right) => StringComparer.OrdinalIgnoreCase.Compare(left, right),
                (IComparable left, _) when y is not null => left.CompareTo(y),
                _ => 0
            };
        }
    }
}

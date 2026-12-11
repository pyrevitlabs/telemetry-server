using Telemetry.Api.Application.DTOs;

namespace Telemetry.Api.Application.Interfaces;

/// <summary>Queries persisted aggregated statistics.</summary>
public interface IStatisticsQueryService
{
    /// <summary>Returns exact period-wide KPI values.</summary>
    Task<StatisticsOverviewDto> GetOverviewAsync(StatisticsQueryFilter filter, CancellationToken cancellationToken);

    /// <summary>Returns the most-used commands.</summary>
    Task<IReadOnlyCollection<StatisticsValueDto>> GetTopCommandsAsync(
        StatisticsQueryFilter filter,
        int limit,
        CancellationToken cancellationToken);

    /// <summary>Returns the most-used extensions.</summary>
    Task<IReadOnlyCollection<StatisticsValueDto>> GetTopExtensionsAsync(
        StatisticsQueryFilter filter,
        int limit,
        CancellationToken cancellationToken);

    /// <summary>Returns users with the most command executions.</summary>
    Task<IReadOnlyCollection<StatisticsValueDto>> GetTopUsersAsync(
        StatisticsQueryFilter filter,
        int limit,
        CancellationToken cancellationToken);

    /// <summary>Returns daily command execution totals.</summary>
    Task<IReadOnlyCollection<StatisticsTrendDto>> GetTrendAsync(
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns command result counters.</summary>
    Task<CommandResultStatisticsDto> GetCommandResultsAsync(
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns aggregated event statistics.</summary>
    Task<IReadOnlyCollection<EventStatisticsDto>> GetEventsAsync(
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns a page of extension rankings.</summary>
    Task<PagedResultDto<ExtensionRankingDto>> GetExtensionsAsync(
        StatisticsQueryFilter filter,
        StatisticsPagingQuery paging,
        CancellationToken cancellationToken);

    /// <summary>Returns detailed statistics for one extension.</summary>
    Task<ExtensionDetailDto?> GetExtensionDetailAsync(
        string extensionId,
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns a page of command rankings.</summary>
    Task<PagedResultDto<CommandRankingDto>> GetCommandsAsync(
        StatisticsQueryFilter filter,
        StatisticsPagingQuery paging,
        CancellationToken cancellationToken);

    /// <summary>Returns detailed statistics for one command.</summary>
    Task<CommandDetailDto?> GetCommandDetailAsync(
        string commandId,
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns a page of user rankings.</summary>
    Task<PagedResultDto<UserRankingDto>> GetUsersAsync(
        StatisticsQueryFilter filter,
        StatisticsPagingQuery paging,
        CancellationToken cancellationToken);

    /// <summary>Returns detailed statistics for one user.</summary>
    Task<UserDetailDto?> GetUserDetailAsync(
        string username,
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns command execution totals grouped by Revit version.</summary>
    Task<IReadOnlyCollection<RevitVersionStatisticsDto>> GetRevitVersionsAsync(
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns daily event totals.</summary>
    Task<IReadOnlyCollection<StatisticsTrendDto>> GetEventTrendAsync(
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns Revit event totals grouped by Revit version.</summary>
    Task<IReadOnlyCollection<RevitVersionStatisticsDto>> GetEventRevitVersionsAsync(
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);

    /// <summary>Returns distinct values available for UI filters.</summary>
    Task<StatisticsFilterOptionsDto> GetFilterOptionsAsync(
        StatisticsQueryFilter filter,
        CancellationToken cancellationToken);
}

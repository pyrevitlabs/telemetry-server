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
}

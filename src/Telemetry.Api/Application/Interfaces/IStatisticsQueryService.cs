using Telemetry.Api.Application.DTOs;

namespace Telemetry.Api.Application.Interfaces;

public interface IStatisticsQueryService
{
    Task<IReadOnlyCollection<StatisticsValueDto>> GetTopCommandsAsync(StatisticsQueryFilter filter, int limit, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<StatisticsValueDto>> GetTopExtensionsAsync(StatisticsQueryFilter filter, int limit, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<StatisticsValueDto>> GetTopUsersAsync(StatisticsQueryFilter filter, int limit, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<StatisticsTrendDto>> GetTrendAsync(StatisticsQueryFilter filter, CancellationToken cancellationToken);
    Task<CommandResultStatisticsDto> GetCommandResultsAsync(StatisticsQueryFilter filter, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<EventStatisticsDto>> GetEventsAsync(StatisticsQueryFilter filter, CancellationToken cancellationToken);
}

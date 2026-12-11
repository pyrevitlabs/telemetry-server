using MongoDB.Driver;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Services;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class MongoNativeStatisticsQueryService : IStatisticsQueryService
{
    private readonly IMongoCollection<EventUsageDaily> _events;
    private readonly IMongoCollection<CommandUsageDaily> _commands;

    public MongoNativeStatisticsQueryService(IMongoDatabase database)
    {
        _events = database.GetCollection<EventUsageDaily>("event_usage_daily");
        _commands = database.GetCollection<CommandUsageDaily>("command_usage_daily");
    }

    public async Task<StatisticsOverviewDto> GetOverviewAsync(StatisticsQueryFilter filter, CancellationToken ct)
    {
        List<CommandUsageDaily> commands = await LoadCommandsAsync(filter, ct);
        List<EventUsageDaily> events = await LoadEventsAsync(filter, ct);
        return StatisticsQueryCalculator.Overview(commands, events);
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopCommandsAsync(
        StatisticsQueryFilter filter, int limit, CancellationToken ct)
    {
        return TopValues(await LoadCommandsAsync(filter, ct), item => item.CommandId, limit);
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopExtensionsAsync(
        StatisticsQueryFilter filter, int limit, CancellationToken ct)
    {
        return TopValues(await LoadCommandsAsync(filter, ct), item => item.ExtensionId, limit);
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopUsersAsync(
        StatisticsQueryFilter filter, int limit, CancellationToken ct)
    {
        return TopValues(await LoadCommandsAsync(filter, ct), item => item.Username, limit);
    }

    public async Task<IReadOnlyCollection<StatisticsTrendDto>> GetTrendAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.CommandTrend(await LoadCommandsAsync(filter, ct));
    }

    public async Task<CommandResultStatisticsDto> GetCommandResultsAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.Results(await LoadCommandsAsync(filter, ct));
    }

    public async Task<IReadOnlyCollection<EventStatisticsDto>> GetEventsAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.Events(await LoadEventsAsync(filter, ct));
    }

    public async Task<PagedResultDto<ExtensionRankingDto>> GetExtensionsAsync(
        StatisticsQueryFilter filter, StatisticsPagingQuery paging, CancellationToken ct)
    {
        return StatisticsQueryCalculator.Extensions(await LoadCommandsAsync(filter, ct), paging);
    }

    public async Task<ExtensionDetailDto?> GetExtensionDetailAsync(
        string extensionId, StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.ExtensionDetail(extensionId,
            await LoadCommandsAsync(WithoutEntityFilters(filter), ct));
    }

    public async Task<PagedResultDto<CommandRankingDto>> GetCommandsAsync(
        StatisticsQueryFilter filter, StatisticsPagingQuery paging, CancellationToken ct)
    {
        return StatisticsQueryCalculator.Commands(await LoadCommandsAsync(filter, ct), paging);
    }

    public async Task<CommandDetailDto?> GetCommandDetailAsync(
        string commandId, StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.CommandDetail(commandId,
            await LoadCommandsAsync(WithoutEntityFilters(filter), ct));
    }

    public async Task<PagedResultDto<UserRankingDto>> GetUsersAsync(
        StatisticsQueryFilter filter, StatisticsPagingQuery paging, CancellationToken ct)
    {
        return StatisticsQueryCalculator.Users(await LoadCommandsAsync(filter, ct), paging);
    }

    public async Task<UserDetailDto?> GetUserDetailAsync(
        string username, StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.UserDetail(username,
            await LoadCommandsAsync(WithoutEntityFilters(filter), ct));
    }

    public async Task<IReadOnlyCollection<RevitVersionStatisticsDto>> GetRevitVersionsAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.RevitVersions(await LoadCommandsAsync(filter, ct));
    }

    public async Task<IReadOnlyCollection<StatisticsTrendDto>> GetEventTrendAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.EventTrend(await LoadEventsAsync(filter, ct));
    }

    public async Task<IReadOnlyCollection<RevitVersionStatisticsDto>> GetEventRevitVersionsAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.EventRevitVersions(await LoadEventsAsync(filter, ct));
    }

    public async Task<StatisticsFilterOptionsDto> GetFilterOptionsAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return StatisticsQueryCalculator.FilterOptions(
            await LoadCommandsAsync(filter, ct),
            await LoadEventsAsync(filter, ct));
    }

    private async Task<List<CommandUsageDaily>> LoadCommandsAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return await _commands.Find(BuildCommandFilter(filter)).ToListAsync(ct);
    }

    private async Task<List<EventUsageDaily>> LoadEventsAsync(
        StatisticsQueryFilter filter, CancellationToken ct)
    {
        return await _events.Find(BuildEventFilter(filter)).ToListAsync(ct);
    }

    private static StatisticsQueryFilter WithoutEntityFilters(StatisticsQueryFilter filter)
    {
        return new StatisticsQueryFilter
        {
            FromUtc = filter.FromUtc,
            ToUtc = filter.ToUtc,
            RevitVersion = filter.RevitVersion
        };
    }

    private static IReadOnlyCollection<StatisticsValueDto> TopValues(
        IEnumerable<CommandUsageDaily> commands, Func<CommandUsageDaily, string> key, int limit)
    {
        return commands
            .GroupBy(key)
            .Select(group => new StatisticsValueDto
            {
                Key = group.Key,
                Count = group.Sum(item => item.ExecutionCount),
                UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
            })
            .OrderByDescending(item => item.Count)
            .Take(limit)
            .ToArray();
    }

    private static FilterDefinition<CommandUsageDaily> BuildCommandFilter(StatisticsQueryFilter filter)
    {
        FilterDefinition<CommandUsageDaily> query = Builders<CommandUsageDaily>.Filter.Empty;
        if (filter.FromUtc is { } from)
        {
            DateTime day = DateTime.SpecifyKind(from.Date, DateTimeKind.Utc);
            query &= Builders<CommandUsageDaily>.Filter.Gte(item => item.DateUtc, day);
        }

        if (filter.ToUtc is { } to)
        {
            DateTime day = DateTime.SpecifyKind(to.Date, DateTimeKind.Utc);
            query &= Builders<CommandUsageDaily>.Filter.Lte(item => item.DateUtc, day);
        }

        if (!string.IsNullOrWhiteSpace(filter.ExtensionId))
        {
            query &= Builders<CommandUsageDaily>.Filter.Eq(item => item.ExtensionId, filter.ExtensionId);
        }

        if (!string.IsNullOrWhiteSpace(filter.CommandId))
        {
            query &= Builders<CommandUsageDaily>.Filter.Eq(item => item.CommandId, filter.CommandId);
        }

        if (!string.IsNullOrWhiteSpace(filter.RevitVersion))
        {
            query &= Builders<CommandUsageDaily>.Filter.Eq(item => item.RevitVersion, filter.RevitVersion);
        }

        if (!string.IsNullOrWhiteSpace(filter.Username))
        {
            string username = StatisticsUsername.Normalize(filter.Username);
            query &= Builders<CommandUsageDaily>.Filter.Eq(item => item.Username, username);
        }

        return query;
    }

    private static FilterDefinition<EventUsageDaily> BuildEventFilter(StatisticsQueryFilter filter)
    {
        FilterDefinition<EventUsageDaily> query = Builders<EventUsageDaily>.Filter.Empty;
        if (filter.FromUtc is { } from)
        {
            DateTime day = DateTime.SpecifyKind(from.Date, DateTimeKind.Utc);
            query &= Builders<EventUsageDaily>.Filter.Gte(item => item.DateUtc, day);
        }

        if (filter.ToUtc is { } to)
        {
            DateTime day = DateTime.SpecifyKind(to.Date, DateTimeKind.Utc);
            query &= Builders<EventUsageDaily>.Filter.Lte(item => item.DateUtc, day);
        }

        if (!string.IsNullOrWhiteSpace(filter.EventType))
        {
            query &= Builders<EventUsageDaily>.Filter.Eq(item => item.EventType, filter.EventType);
        }

        if (!string.IsNullOrWhiteSpace(filter.RevitVersion))
        {
            query &= Builders<EventUsageDaily>.Filter.Eq(item => item.RevitVersion, filter.RevitVersion);
        }

        if (!string.IsNullOrWhiteSpace(filter.Username))
        {
            string username = StatisticsUsername.Normalize(filter.Username);
            query &= Builders<EventUsageDaily>.Filter.Eq(item => item.Username, username);
        }

        return query;
    }
}

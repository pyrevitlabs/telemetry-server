using MongoDB.Driver;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;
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
        List<CommandUsageDaily> commands = await Commands(filter, ct);
        List<EventUsageDaily> events = await Events(filter, ct);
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

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopCommandsAsync(StatisticsQueryFilter filter,
        int limit, CancellationToken ct)
    {
        return (await Commands(filter, ct))
            .GroupBy(item => item.CommandId)
            .Select(Value)
            .OrderByDescending(item => item.Count).Take(limit)
            .ToArray();
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopExtensionsAsync(StatisticsQueryFilter filter,
        int limit, CancellationToken ct)
    {
        return (await Commands(filter, ct))
            .GroupBy(item => item.ExtensionId)
            .Select(Value)
            .OrderByDescending(item => item.Count)
            .Take(limit)
            .ToArray();
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopUsersAsync(StatisticsQueryFilter filter,
        int limit, CancellationToken ct)
    {
        return (await Commands(filter, ct))
            .GroupBy(item => item.Username)
            .Select(Value)
            .OrderByDescending(item => item.Count)
            .Take(limit)
            .ToArray();
    }

    public async Task<IReadOnlyCollection<StatisticsTrendDto>> GetTrendAsync(StatisticsQueryFilter filter,
        CancellationToken ct)
    {
        return (await Commands(filter, ct))
            .GroupBy(item => item.DateUtc)
            .Select(group =>
            new StatisticsTrendDto
            {
                DateUtc = group.Key,
                Count = group.Sum(item => item.ExecutionCount),
                UniqueUsers = group.Select(item => item.Username)
                    .Distinct()
                    .LongCount()
            })
            .OrderBy(item => item.DateUtc)
            .ToArray();
    }

    public async Task<CommandResultStatisticsDto> GetCommandResultsAsync(StatisticsQueryFilter filter,
        CancellationToken ct)
    {
        List<CommandUsageDaily> items = await Commands(filter, ct);
        return new CommandResultStatisticsDto
        {
            SuccessCount = items.Sum(item => item.SuccessCount),
            ErrorCount = items.Sum(item => item.ErrorCount),
            SystemExitCount = items.Sum(item => item.SystemExitCount),
            UnknownCount = items.Sum(item => item.UnknownCount)
        };
    }

    public async Task<IReadOnlyCollection<EventStatisticsDto>> GetEventsAsync(StatisticsQueryFilter filter,
        CancellationToken ct)
    {
        return (await Events(filter, ct)).GroupBy(item => item.EventType).Select(group =>
            new EventStatisticsDto
            {
                EventType = group.Key,
                EventCount = group.Sum(item => item.EventCount),
                CancelCount = group.Sum(item => item.CancelCount),
                UniqueUsers = group.Select(item => item.Username).
                    Distinct()
                    .LongCount()
            })
            .ToArray();
    }

    private async Task<List<CommandUsageDaily>> Commands(StatisticsQueryFilter filter, CancellationToken ct)
    {
        FilterDefinition<CommandUsageDaily> query = Builders<CommandUsageDaily>.Filter.Empty;
        if (filter.FromUtc.HasValue)
        {
            query &= Builders<CommandUsageDaily>.Filter.Gte(item => item.DateUtc, filter.FromUtc.Value.Date);
        }

        if (filter.ToUtc.HasValue)
        {
            query &= Builders<CommandUsageDaily>.Filter.Lt(item => item.DateUtc,
                filter.ToUtc.Value.Date.AddDays(1));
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

        return await _commands.Find(query).ToListAsync(ct);
    }

    private async Task<List<EventUsageDaily>> Events(StatisticsQueryFilter filter, CancellationToken ct)
    {
        FilterDefinition<EventUsageDaily> query = Builders<EventUsageDaily>.Filter.Empty;
        if (filter.FromUtc.HasValue)
        {
            query &= Builders<EventUsageDaily>.Filter.Gte(item => item.DateUtc, filter.FromUtc.Value.Date);
        }

        if (filter.ToUtc.HasValue)
        {
            query &= Builders<EventUsageDaily>.Filter.Lt(item => item.DateUtc, filter.ToUtc.Value.Date.AddDays(1));
        }

        if (!string.IsNullOrWhiteSpace(filter.RevitVersion))
        {
            query &= Builders<EventUsageDaily>.Filter.Eq(item => item.RevitVersion, filter.RevitVersion);
        }

        return await _events.Find(query).ToListAsync(ct);
    }

    private static StatisticsValueDto Value<T>(IGrouping<string, T> group) where T : class
    {
        return new StatisticsValueDto
        {
            Key = group.Key,
            Count =
                group.Sum(item => item switch {CommandUsageDaily command => command.ExecutionCount, _ => 0}),
            UniqueUsers =
                group.Select(item => item switch {CommandUsageDaily command => command.Username, _ => ""})
                    .Distinct()
                    .LongCount()
        };
    }
}

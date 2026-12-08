using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class EfStatisticsQueryService : IStatisticsQueryService
{
    private readonly ApplicationDbContext _context;

    public EfStatisticsQueryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StatisticsOverviewDto> GetOverviewAsync(StatisticsQueryFilter filter,
        CancellationToken cancellationToken)
    {
        var commands = await Commands(filter).ToArrayAsync(cancellationToken);
        var events = await Events(filter).ToArrayAsync(cancellationToken);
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
        int limit, CancellationToken cancellationToken)
    {
        return await Commands(filter)
            .GroupBy(item => item.CommandId)
            .Select(group =>
                new StatisticsValueDto
                {
                    Key = group.Key,
                    Count = group.Sum(item => item.ExecutionCount),
                    UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
                })
            .OrderByDescending(item => item.Count)
            .Take(limit).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopExtensionsAsync(StatisticsQueryFilter filter,
        int limit, CancellationToken cancellationToken)
    {
        return await Commands(filter)
            .GroupBy(item => item.ExtensionId)
            .Select(group =>
                new StatisticsValueDto
                {
                    Key = group.Key,
                    Count = group.Sum(item => item.ExecutionCount),
                    UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
                })
            .OrderByDescending(item => item.Count)
            .Take(limit).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopUsersAsync(StatisticsQueryFilter filter,
        int limit, CancellationToken cancellationToken)
    {
        return await Commands(filter)
            .GroupBy(item => item.Username)
            .Select(group => new StatisticsValueDto
            {
                Key = group.Key, Count = group.Sum(item => item.ExecutionCount), UniqueUsers = 1
            })
            .OrderByDescending(item => item.Count)
            .Take(limit)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<StatisticsTrendDto>> GetTrendAsync(StatisticsQueryFilter filter,
        CancellationToken cancellationToken)
    {
        return await Commands(filter)
            .GroupBy(item => item.DateUtc)
            .Select(group =>
                new StatisticsTrendDto
                {
                    DateUtc = group.Key,
                    Count = group.Sum(item => item.ExecutionCount),
                    UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
                })
            .OrderBy(item => item.DateUtc)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<CommandResultStatisticsDto> GetCommandResultsAsync(StatisticsQueryFilter filter,
        CancellationToken cancellationToken)
    {
        return await Commands(filter)
            .GroupBy(_ => 1)
            .Select(group => new CommandResultStatisticsDto
            {
                SuccessCount = group.Sum(item => item.SuccessCount),
                ErrorCount = group.Sum(item => item.ErrorCount),
                SystemExitCount = group.Sum(item => item.SystemExitCount),
                UnknownCount = group.Sum(item => item.UnknownCount)
            })
            .SingleOrDefaultAsync(cancellationToken) ?? new CommandResultStatisticsDto();
    }

    public async Task<IReadOnlyCollection<EventStatisticsDto>> GetEventsAsync(StatisticsQueryFilter filter,
        CancellationToken cancellationToken)
    {
        return await Events(filter).GroupBy(item => item.EventType).Select(group =>
                new EventStatisticsDto
                {
                    EventType = group.Key,
                    EventCount = group.Sum(item => item.EventCount),
                    CancelCount = group.Sum(item => item.CancelCount),
                    UniqueUsers = group.Select(item => item.Username).Distinct().LongCount()
                })
            .ToArrayAsync(cancellationToken);
    }

    private IQueryable<Domain.Models.CommandUsageDaily> Commands(StatisticsQueryFilter filter)
    {
        return Apply(_context.CommandUsageDaily.AsNoTracking(), filter);
    }

    private IQueryable<Domain.Models.EventUsageDaily> Events(StatisticsQueryFilter filter)
    {
        IQueryable<Domain.Models.EventUsageDaily> query = _context.EventUsageDaily.AsNoTracking();
        if (filter.FromUtc.HasValue)
        {
            query = query.Where(item => item.DateUtc >= filter.FromUtc.Value.Date);
        }

        if (filter.ToUtc.HasValue)
        {
            query = query.Where(item => item.DateUtc < filter.ToUtc.Value.Date.AddDays(1));
        }

        if (!string.IsNullOrWhiteSpace(filter.RevitVersion))
        {
            query = query.Where(item => item.RevitVersion == filter.RevitVersion);
        }

        return query;
    }

    private static IQueryable<Domain.Models.CommandUsageDaily> Apply(
        IQueryable<Domain.Models.CommandUsageDaily> query, StatisticsQueryFilter filter)
    {
        if (filter.FromUtc.HasValue)
        {
            query = query.Where(item => item.DateUtc >= filter.FromUtc.Value.Date);
        }

        if (filter.ToUtc.HasValue)
        {
            query = query.Where(item => item.DateUtc < filter.ToUtc.Value.Date.AddDays(1));
        }

        if (!string.IsNullOrWhiteSpace(filter.ExtensionId))
        {
            query = query.Where(item => item.ExtensionId == filter.ExtensionId);
        }

        if (!string.IsNullOrWhiteSpace(filter.CommandId))
        {
            query = query.Where(item => item.CommandId == filter.CommandId);
        }

        if (!string.IsNullOrWhiteSpace(filter.RevitVersion))
        {
            query = query.Where(item => item.RevitVersion == filter.RevitVersion);
        }

        return query;
    }
}

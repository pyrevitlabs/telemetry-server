using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Services;
using Telemetry.Api.Domain.Models;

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
        CommandUsageDaily[] commands = await LoadCommandsAsync(filter, cancellationToken);
        EventUsageDaily[] events = await LoadEventsAsync(filter, cancellationToken);
        return StatisticsQueryCalculator.Overview(commands, events);
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopCommandsAsync(StatisticsQueryFilter filter,
        int limit, CancellationToken cancellationToken)
    {
        return TopValues(await LoadCommandsAsync(filter, cancellationToken), item => item.CommandId, limit);
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopExtensionsAsync(StatisticsQueryFilter filter,
        int limit, CancellationToken cancellationToken)
    {
        return TopValues(await LoadCommandsAsync(filter, cancellationToken), item => item.ExtensionId, limit);
    }

    public async Task<IReadOnlyCollection<StatisticsValueDto>> GetTopUsersAsync(StatisticsQueryFilter filter,
        int limit, CancellationToken cancellationToken)
    {
        return TopValues(await LoadCommandsAsync(filter, cancellationToken), item => item.Username, limit);
    }

    public async Task<IReadOnlyCollection<StatisticsTrendDto>> GetTrendAsync(StatisticsQueryFilter filter,
        CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.CommandTrend(await LoadCommandsAsync(filter, cancellationToken));
    }

    public async Task<CommandResultStatisticsDto> GetCommandResultsAsync(StatisticsQueryFilter filter,
        CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.Results(await LoadCommandsAsync(filter, cancellationToken));
    }

    public async Task<IReadOnlyCollection<EventStatisticsDto>> GetEventsAsync(StatisticsQueryFilter filter,
        CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.Events(await LoadEventsAsync(filter, cancellationToken));
    }

    public async Task<PagedResultDto<ExtensionRankingDto>> GetExtensionsAsync(
        StatisticsQueryFilter filter, StatisticsPagingQuery paging, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.Extensions(await LoadCommandsAsync(filter, cancellationToken), paging);
    }

    public async Task<ExtensionDetailDto?> GetExtensionDetailAsync(
        string extensionId, StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.ExtensionDetail(extensionId,
            await LoadCommandsAsync(WithoutEntityFilters(filter), cancellationToken));
    }

    public async Task<PagedResultDto<CommandRankingDto>> GetCommandsAsync(
        StatisticsQueryFilter filter, StatisticsPagingQuery paging, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.Commands(await LoadCommandsAsync(filter, cancellationToken), paging);
    }

    public async Task<CommandDetailDto?> GetCommandDetailAsync(
        string commandId, StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.CommandDetail(commandId,
            await LoadCommandsAsync(WithoutEntityFilters(filter), cancellationToken));
    }

    public async Task<PagedResultDto<UserRankingDto>> GetUsersAsync(
        StatisticsQueryFilter filter, StatisticsPagingQuery paging, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.Users(await LoadCommandsAsync(filter, cancellationToken), paging);
    }

    public async Task<UserDetailDto?> GetUserDetailAsync(
        string username, StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.UserDetail(username,
            await LoadCommandsAsync(WithoutEntityFilters(filter), cancellationToken));
    }

    public async Task<IReadOnlyCollection<RevitVersionStatisticsDto>> GetRevitVersionsAsync(
        StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.RevitVersions(await LoadCommandsAsync(filter, cancellationToken));
    }

    public async Task<IReadOnlyCollection<StatisticsTrendDto>> GetEventTrendAsync(
        StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.EventTrend(await LoadEventsAsync(filter, cancellationToken));
    }

    public async Task<IReadOnlyCollection<RevitVersionStatisticsDto>> GetEventRevitVersionsAsync(
        StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.EventRevitVersions(await LoadEventsAsync(filter, cancellationToken));
    }

    public async Task<StatisticsFilterOptionsDto> GetFilterOptionsAsync(
        StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return StatisticsQueryCalculator.FilterOptions(
            await LoadCommandsAsync(filter, cancellationToken),
            await LoadEventsAsync(filter, cancellationToken));
    }

    private async Task<CommandUsageDaily[]> LoadCommandsAsync(
        StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return await ApplyCommands(_context.CommandUsageDaily.AsNoTracking(), filter)
            .ToArrayAsync(cancellationToken);
    }

    private async Task<EventUsageDaily[]> LoadEventsAsync(
        StatisticsQueryFilter filter, CancellationToken cancellationToken)
    {
        return await ApplyEvents(_context.EventUsageDaily.AsNoTracking(), filter)
            .ToArrayAsync(cancellationToken);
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

    private static IQueryable<CommandUsageDaily> ApplyCommands(
        IQueryable<CommandUsageDaily> query, StatisticsQueryFilter filter)
    {
        if (filter.FromUtc is { } from)
        {
            DateTime day = DateTime.SpecifyKind(from.Date, DateTimeKind.Utc);
            query = query.Where(item => item.DateUtc >= day);
        }

        if (filter.ToUtc is { } to)
        {
            DateTime day = DateTime.SpecifyKind(to.Date, DateTimeKind.Utc);
            query = query.Where(item => item.DateUtc <= day);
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

        if (!string.IsNullOrWhiteSpace(filter.Username))
        {
            string username = StatisticsUsername.Normalize(filter.Username);
            query = query.Where(item => item.Username == username);
        }

        return query;
    }

    private static IQueryable<EventUsageDaily> ApplyEvents(
        IQueryable<EventUsageDaily> query, StatisticsQueryFilter filter)
    {
        if (filter.FromUtc is { } from)
        {
            DateTime day = DateTime.SpecifyKind(from.Date, DateTimeKind.Utc);
            query = query.Where(item => item.DateUtc >= day);
        }

        if (filter.ToUtc is { } to)
        {
            DateTime day = DateTime.SpecifyKind(to.Date, DateTimeKind.Utc);
            query = query.Where(item => item.DateUtc <= day);
        }

        if (!string.IsNullOrWhiteSpace(filter.EventType))
        {
            query = query.Where(item => item.EventType == filter.EventType);
        }

        if (!string.IsNullOrWhiteSpace(filter.RevitVersion))
        {
            query = query.Where(item => item.RevitVersion == filter.RevitVersion);
        }

        if (!string.IsNullOrWhiteSpace(filter.Username))
        {
            string username = StatisticsUsername.Normalize(filter.Username);
            query = query.Where(item => item.Username == username);
        }

        return query;
    }
}

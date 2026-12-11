using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class EfStatisticsJobStateRepository : IStatisticsJobStateRepository
{
    private readonly ApplicationDbContext _context;

    public EfStatisticsJobStateRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<DateTime>> RecoverInterruptedDaysAsync(CancellationToken cancellationToken)
    {
        List<StatisticsJobState> interrupted = await _context.StatisticsJobStates
            .Where(item => item.Status == "running" || item.Status == "interrupted")
            .ToListAsync(cancellationToken);

        foreach (StatisticsJobState state in interrupted)
        {
            _context.Entry(state).Property(item => item.Status).CurrentValue = "interrupted";
        }

        await _context.SaveChangesAsync(cancellationToken);
        return interrupted.Select(item => item.DateUtc).Distinct().Order().ToArray();
    }

    public Task<StatisticsJobState?> GetAsync(string statisticsType, DateTime dateUtc,
        CancellationToken cancellationToken)
    {
        return _context.StatisticsJobStates.AsNoTracking()
            .SingleOrDefaultAsync(item =>
                    item.StatisticsType == statisticsType && item.DateUtc == dateUtc,
                cancellationToken);
    }

    public async Task<bool> TryStartAsync(string statisticsType, DateTime dateUtc,
        string algorithmVersion, CancellationToken cancellationToken)
    {
        StatisticsJobState? existing = await _context.StatisticsJobStates
            .SingleOrDefaultAsync(item => 
                    item.StatisticsType == statisticsType && item.DateUtc == dateUtc,
                cancellationToken);
        
        if (existing is {Status: "running"})
        {
            return false;
        }

        if (existing == null)
        {
            await _context.StatisticsJobStates.AddAsync(
                new StatisticsJobState
                {
                    Id = Guid.NewGuid(),
                    StatisticsType = statisticsType,
                    DateUtc = dateUtc,
                    Status = "running",
                    StartedUtc = DateTime.UtcNow,
                    AlgorithmVersion = algorithmVersion
                }, cancellationToken);
        }
        else
        {
            _context.Entry(existing).CurrentValues.SetValues(new StatisticsJobState
            {
                Id = existing.Id,
                StatisticsType = statisticsType,
                DateUtc = dateUtc,
                Status = "running",
                StartedUtc = DateTime.UtcNow,
                AlgorithmVersion = algorithmVersion
            });
        }

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }

    public async Task MarkCompletedAsync(string statisticsType, DateTime dateUtc,
        DateTime completedUtc, CancellationToken cancellationToken)
    {
        StatisticsJobState state = await RequiredAsync(statisticsType, dateUtc, cancellationToken);
        _context.Entry(state).CurrentValues.SetValues(new StatisticsJobState
        {
            Id = state.Id,
            StatisticsType = state.StatisticsType,
            DateUtc = state.DateUtc,
            Status = "completed",
            StartedUtc = state.StartedUtc,
            CompletedUtc = completedUtc,
            AlgorithmVersion = state.AlgorithmVersion
        });
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkFailedAsync(string statisticsType, DateTime dateUtc,
        string error, CancellationToken cancellationToken)
    {
        StatisticsJobState state = await RequiredAsync(statisticsType, dateUtc, cancellationToken);
        _context.Entry(state).CurrentValues.SetValues(new StatisticsJobState
        {
            Id = state.Id,
            StatisticsType = state.StatisticsType,
            DateUtc = state.DateUtc,
            Status = "failed",
            StartedUtc = state.StartedUtc,
            AlgorithmVersion = state.AlgorithmVersion,
            Error = error
        });
        await _context.SaveChangesAsync(cancellationToken);
    }

    private Task<StatisticsJobState> RequiredAsync(string statisticsType, DateTime dateUtc,
        CancellationToken cancellationToken)
    {
        return _context.StatisticsJobStates
            .SingleAsync(item => item.StatisticsType == statisticsType && item.DateUtc == dateUtc,
                cancellationToken);
    }
}

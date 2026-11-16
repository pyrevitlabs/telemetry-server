using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class EfStatisticsJobStateRepository(ApplicationDbContext context) : IStatisticsJobStateRepository
{
    public Task<StatisticsJobState?> GetAsync(string statisticsType, DateTime dateUtc,
        CancellationToken cancellationToken) => context.StatisticsJobStates.AsNoTracking()
        .SingleOrDefaultAsync(item => item.StatisticsType == statisticsType && item.DateUtc == dateUtc,
            cancellationToken);

    public async Task<bool> TryStartAsync(string statisticsType, DateTime dateUtc,
        string algorithmVersion, CancellationToken cancellationToken)
    {
        StatisticsJobState? existing = await context.StatisticsJobStates
            .SingleOrDefaultAsync(item => item.StatisticsType == statisticsType && item.DateUtc == dateUtc,
                cancellationToken);
        if (existing is {Status: "running"})
        {
            return false;
        }

        if (existing == null)
        {
            await context.StatisticsJobStates.AddAsync(new StatisticsJobState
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
            context.StatisticsJobStates.Update(new StatisticsJobState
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
            await context.SaveChangesAsync(cancellationToken);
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
        state = new StatisticsJobState
        {
            Id = state.Id,
            StatisticsType = state.StatisticsType,
            DateUtc = state.DateUtc,
            Status = "completed",
            StartedUtc = state.StartedUtc,
            CompletedUtc = completedUtc,
            AlgorithmVersion = state.AlgorithmVersion
        };
        context.StatisticsJobStates.Update(state);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkFailedAsync(string statisticsType, DateTime dateUtc,
        string error, CancellationToken cancellationToken)
    {
        StatisticsJobState state = await RequiredAsync(statisticsType, dateUtc, cancellationToken);
        context.StatisticsJobStates.Update(new StatisticsJobState
        {
            Id = state.Id,
            StatisticsType = state.StatisticsType,
            DateUtc = state.DateUtc,
            Status = "failed",
            StartedUtc = state.StartedUtc,
            AlgorithmVersion = state.AlgorithmVersion,
            Error = error
        });
        await context.SaveChangesAsync(cancellationToken);
    }

    private Task<StatisticsJobState> RequiredAsync(string statisticsType, DateTime dateUtc,
        CancellationToken cancellationToken) => context.StatisticsJobStates
        .SingleAsync(item => item.StatisticsType == statisticsType && item.DateUtc == dateUtc,
            cancellationToken);
}

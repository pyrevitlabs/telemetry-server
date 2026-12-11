using MongoDB.Driver;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class MongoNativeStatisticsJobStateRepository : IStatisticsJobStateRepository
{
    private readonly IMongoCollection<StatisticsJobState> _states;

    public MongoNativeStatisticsJobStateRepository(IMongoDatabase database)
    {
        _states = database.GetCollection<StatisticsJobState>("statistics_job_state");
    }

    public async Task<IReadOnlyCollection<DateTime>> RecoverInterruptedDaysAsync(CancellationToken cancellationToken)
    {
        await _states.UpdateManyAsync(item => item.Status == "running",
            Builders<StatisticsJobState>.Update.Set(item => item.Status, "interrupted"),
            cancellationToken: cancellationToken);

        List<DateTime> days = await _states.Find(item => item.Status == "interrupted")
            .Project(item => item.DateUtc)
            .ToListAsync(cancellationToken);
        return days.Distinct().Order().ToArray();
    }

    public async Task<StatisticsJobState?> GetAsync(string statisticsType, DateTime dateUtc,
        CancellationToken cancellationToken)
    {
        return await _states
            .Find(item => item.StatisticsType == statisticsType && item.DateUtc == dateUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> TryStartAsync(string statisticsType, DateTime dateUtc, string algorithmVersion,
        CancellationToken cancellationToken)
    {
        await _states.Indexes.CreateOneAsync(new CreateIndexModel<StatisticsJobState>(
            Builders<StatisticsJobState>.IndexKeys
                .Ascending(item => item.StatisticsType)
                .Ascending(item => item.DateUtc),
            new CreateIndexOptions {Unique = true}), cancellationToken: cancellationToken);
        
        StatisticsJobState? current = await GetAsync(statisticsType, dateUtc, cancellationToken);
        
        if (current is {Status: "running"})
        {
            return false;
        }

        StatisticsJobState next = new()
        {
            Id = current?.Id ?? Guid.NewGuid(),
            StatisticsType = statisticsType,
            DateUtc = dateUtc,
            Status = "running",
            StartedUtc = DateTime.UtcNow,
            AlgorithmVersion = algorithmVersion
        };
        
        ReplaceOneResult result = await _states.ReplaceOneAsync(
            item => item.StatisticsType == statisticsType && item.DateUtc == dateUtc, next,
            new ReplaceOptions {IsUpsert = true}, cancellationToken);
        
        return result.IsAcknowledged;
    }

    public async Task MarkCompletedAsync(string statisticsType, DateTime dateUtc, DateTime completedUtc,
        CancellationToken cancellationToken)
    {
        await _states.UpdateOneAsync(item => item.StatisticsType == statisticsType && item.DateUtc == dateUtc,
            Builders<StatisticsJobState>.Update
                .Set(item => item.Status, "completed")
                .Set(item => item.CompletedUtc, completedUtc), cancellationToken: cancellationToken);
    }

    public async Task MarkFailedAsync(string statisticsType, DateTime dateUtc, string error,
        CancellationToken cancellationToken)
    {
        await _states.UpdateOneAsync(item => item.StatisticsType == statisticsType && item.DateUtc == dateUtc,
            Builders<StatisticsJobState>.Update
                .Set(item => item.Status, "failed")
                .Set(item => item.Error, error),
            cancellationToken: cancellationToken);
    }
}

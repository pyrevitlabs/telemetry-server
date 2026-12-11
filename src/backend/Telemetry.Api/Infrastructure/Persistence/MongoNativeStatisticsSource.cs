using MongoDB.Driver;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class MongoNativeStatisticsSource : ITelemetryStatisticsSource
{
    private readonly IMongoCollection<EventRecord> _events;
    private readonly IMongoCollection<ScriptRecord> _scripts;
    private readonly IMongoDatabase _database;

    public MongoNativeStatisticsSource(IMongoDatabase database)
    {
        _database = database;
        _events = database.GetCollection<EventRecord>("events");
        _scripts = database.GetCollection<ScriptRecord>("scripts");
    }

    public Task EnsureTimestampIndexesAsync(CancellationToken cancellationToken)
    {
        return MongoTelemetryIndexes.EnsureTimestampIndexesAsync(_database, cancellationToken);
    }

    public async Task<DateTime?> GetOldestTimestampUtcAsync(CancellationToken cancellationToken)
    {
        var script = await _scripts.Find(Builders<ScriptRecord>.Filter.Empty)
            .SortBy(item => item.ExecTimestamp)
            .Limit(1)
            .Project(item => new {item.ExecTimestamp})
            .FirstOrDefaultAsync(cancellationToken);
        var revitEvent = await _events.Find(Builders<EventRecord>.Filter.Empty)
            .SortBy(item => item.Timestamp)
            .Limit(1)
            .Project(item => new {item.Timestamp})
            .FirstOrDefaultAsync(cancellationToken);

        return new[] {script?.ExecTimestamp, revitEvent?.Timestamp}.Min()?.UtcDateTime;
    }

    public async IAsyncEnumerable<ScriptRecord> ReadScriptsAsync(DateTime fromUtc, DateTime toUtc,
        int batchSize, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using IAsyncCursor<ScriptRecord> cursor = await _scripts.Find(
                Builders<ScriptRecord>.Filter.Gte(item => item.ExecTimestamp,
                    new DateTimeOffset(fromUtc, TimeSpan.Zero)) &
                Builders<ScriptRecord>.Filter.Lt(item => item.ExecTimestamp,
                    new DateTimeOffset(toUtc, TimeSpan.Zero)),
                new FindOptions {BatchSize = batchSize})
            .ToCursorAsync(cancellationToken);

        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (ScriptRecord item in cursor.Current)
            {
                yield return item;
            }
        }
    }

    public async IAsyncEnumerable<EventRecord> ReadEventsAsync(DateTime fromUtc, DateTime toUtc,
        int batchSize, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using IAsyncCursor<EventRecord> cursor = await _events.Find(
                Builders<EventRecord>.Filter.Gte(item => item.Timestamp,
                    new DateTimeOffset(fromUtc, TimeSpan.Zero)) &
                Builders<EventRecord>.Filter.Lt(item => item.Timestamp, new DateTimeOffset(toUtc, TimeSpan.Zero)),
                new FindOptions {BatchSize = batchSize})
            .ToCursorAsync(cancellationToken);

        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (EventRecord item in cursor.Current)
            {
                yield return item;
            }
        }
    }
}

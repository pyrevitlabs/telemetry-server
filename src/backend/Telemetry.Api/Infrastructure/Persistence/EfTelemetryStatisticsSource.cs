using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class EfTelemetryStatisticsSource : ITelemetryStatisticsSource
{
    private readonly ApplicationDbContext _context;
    private readonly IMongoDatabase? _mongoDatabase;

    public EfTelemetryStatisticsSource(ApplicationDbContext context, IMongoDatabase? mongoDatabase = null)
    {
        _context = context;
        _mongoDatabase = mongoDatabase;
    }

    public Task EnsureTimestampIndexesAsync(CancellationToken cancellationToken)
    {
        // Relational indexes are installed by migrations before the worker starts.
        return _mongoDatabase is null
            ? Task.CompletedTask
            : MongoTelemetryIndexes.EnsureTimestampIndexesAsync(_mongoDatabase, cancellationToken);
    }

    public async Task<DateTime?> GetOldestTimestampUtcAsync(CancellationToken cancellationToken)
    {
        if (_context.Database.IsSqlite())
        {
            DateTime? oldestScript = await _context.ScriptRecords.Select(item =>
                    (DateTime?)EF.Property<DateTime>(item, ApplicationDbContext.StatisticsTimestampUtc))
                .OrderBy(item => item).FirstOrDefaultAsync(cancellationToken);
            DateTime? oldestEvent = await _context.EventRecords.Select(item =>
                    (DateTime?)EF.Property<DateTime>(item, ApplicationDbContext.StatisticsTimestampUtc))
                .OrderBy(item => item).FirstOrDefaultAsync(cancellationToken);
            DateTime? oldest = new[] {oldestScript, oldestEvent}.Min();
            return oldest is { } timestamp ? DateTime.SpecifyKind(timestamp, DateTimeKind.Utc) : null;
        }

        DateTimeOffset? script = await _context.ScriptRecords
            .OrderBy(item => item.ExecTimestamp)
            .Select(item => (DateTimeOffset?)item.ExecTimestamp)
            .FirstOrDefaultAsync(cancellationToken);
        DateTimeOffset? revitEvent = await _context.EventRecords
            .OrderBy(item => item.Timestamp)
            .Select(item => (DateTimeOffset?)item.Timestamp)
            .FirstOrDefaultAsync(cancellationToken);

        return new[] {script, revitEvent}.Min()?.UtcDateTime;
    }

    public IAsyncEnumerable<ScriptRecord> ReadScriptsAsync(DateTime fromUtc, DateTime toUtc,
        int batchSize, CancellationToken cancellationToken)
    {
        IQueryable<ScriptRecord> scripts = _context.ScriptRecords.AsNoTracking();
        if (_context.Database.IsSqlite())
        {
            return ReadSqliteRange(scripts, fromUtc, toUtc);
        }

        return scripts.Where(item => item.ExecTimestamp >= new DateTimeOffset(fromUtc, TimeSpan.Zero)
                                     && item.ExecTimestamp < new DateTimeOffset(toUtc, TimeSpan.Zero))
            .AsAsyncEnumerable();
    }

    public IAsyncEnumerable<EventRecord> ReadEventsAsync(DateTime fromUtc, DateTime toUtc,
        int batchSize, CancellationToken cancellationToken)
    {
        IQueryable<EventRecord> events = _context.EventRecords.AsNoTracking();
        if (_context.Database.IsSqlite())
        {
            return ReadSqliteRange(events, fromUtc, toUtc);
        }

        return events.Where(item => item.Timestamp >= new DateTimeOffset(fromUtc, TimeSpan.Zero)
                                     && item.Timestamp < new DateTimeOffset(toUtc, TimeSpan.Zero))
            .AsAsyncEnumerable();
    }

    private static IAsyncEnumerable<TEntity> ReadSqliteRange<TEntity>(
        IQueryable<TEntity> records, DateTime fromUtc, DateTime toUtc)
        where TEntity : class
    {
        return records.Where(item => EF.Property<DateTime>(item, ApplicationDbContext.StatisticsTimestampUtc) >= fromUtc
                                     && EF.Property<DateTime>(item, ApplicationDbContext.StatisticsTimestampUtc) < toUtc)
            .AsAsyncEnumerable();
    }
}

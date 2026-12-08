using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class EfTelemetryStatisticsSource : ITelemetryStatisticsSource
{
    private readonly ApplicationDbContext _context;

    public EfTelemetryStatisticsSource(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DateTime?> GetOldestTimestampUtcAsync(CancellationToken cancellationToken)
    {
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
        return _context.ScriptRecords
            .AsNoTracking()
            .Where(item => item.ExecTimestamp >= new DateTimeOffset(fromUtc, TimeSpan.Zero) 
                           && item.ExecTimestamp < new DateTimeOffset(toUtc, TimeSpan.Zero))
            .AsAsyncEnumerable();
    }

    public IAsyncEnumerable<EventRecord> ReadEventsAsync(DateTime fromUtc, DateTime toUtc,
        int batchSize, CancellationToken cancellationToken)
    {
        return _context.EventRecords
            .AsNoTracking()
            .Where(item => item.Timestamp >= new DateTimeOffset(fromUtc, TimeSpan.Zero) 
                           && item.Timestamp < new DateTimeOffset(toUtc, TimeSpan.Zero))
            .AsAsyncEnumerable();
    }
}
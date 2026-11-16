using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class EfTelemetryStatisticsSource(ApplicationDbContext context) : ITelemetryStatisticsSource
{
    public IAsyncEnumerable<ScriptRecord> ReadScriptsAsync(DateTime fromUtc, DateTime toUtc,
        int batchSize, CancellationToken cancellationToken)
    {
        return context.ScriptRecords
            .AsNoTracking()
            .Where(item => item.ExecTimestamp >= new DateTimeOffset(fromUtc, TimeSpan.Zero) &&
                           item.ExecTimestamp < new DateTimeOffset(toUtc, TimeSpan.Zero))
            .AsAsyncEnumerable();
    }

    public IAsyncEnumerable<EventRecord> ReadEventsAsync(DateTime fromUtc, DateTime toUtc,
        int batchSize, CancellationToken cancellationToken)
    {
        return context.EventRecords
            .AsNoTracking()
            .Where(item => item.Timestamp >= new DateTimeOffset(fromUtc, TimeSpan.Zero) &&
                           item.Timestamp < new DateTimeOffset(toUtc, TimeSpan.Zero))
            .AsAsyncEnumerable();
    }
}

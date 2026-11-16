using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Interfaces;

public interface ITelemetryStatisticsSource
{
    IAsyncEnumerable<ScriptRecord> ReadScriptsAsync(
        DateTime fromUtc,
        DateTime toUtc,
        int batchSize,
        CancellationToken cancellationToken);

    IAsyncEnumerable<EventRecord> ReadEventsAsync(
        DateTime fromUtc,
        DateTime toUtc,
        int batchSize,
        CancellationToken cancellationToken);
}

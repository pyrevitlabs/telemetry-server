using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Interfaces;

/// <summary>Reads source telemetry for a bounded UTC interval.</summary>
public interface ITelemetryStatisticsSource
{
    /// <summary>Ensures the source has indexes for timestamp range queries.</summary>
    Task EnsureTimestampIndexesAsync(CancellationToken cancellationToken);

    /// <summary>Gets the earliest execution or event timestamp in UTC.</summary>
    Task<DateTime?> GetOldestTimestampUtcAsync(CancellationToken cancellationToken);

    /// <summary>Streams script records for the requested interval.</summary>
    IAsyncEnumerable<ScriptRecord> ReadScriptsAsync(
        DateTime fromUtc,
        DateTime toUtc,
        int batchSize,
        CancellationToken cancellationToken);

    /// <summary>Streams event records for the requested interval.</summary>
    IAsyncEnumerable<EventRecord> ReadEventsAsync(
        DateTime fromUtc,
        DateTime toUtc,
        int batchSize,
        CancellationToken cancellationToken);
}

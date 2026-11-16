namespace Telemetry.Api.Application.Options;

/// <summary>Configuration for background statistics processing.</summary>
public sealed class StatisticsOptions
{
    /// <summary>Whether background processing is enabled.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>Daily execution time in UTC.</summary>
    public string ScheduleUtc { get; init; } = "02:00";

    /// <summary>Number of recent days reprocessed on each run.</summary>
    public int ReprocessDays { get; init; } = 3;

    /// <summary>Number of historical days processed on startup.</summary>
    public int InitialBackfillDays { get; init; } = 90;

    /// <summary>Maximum source records requested per batch.</summary>
    public int BatchSize { get; init; } = 5000;
}
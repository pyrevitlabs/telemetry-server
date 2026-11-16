namespace Telemetry.Api.Application.Options;

public sealed class StatisticsOptions
{
    public bool Enabled { get; init; } = true;
    public string ScheduleUtc { get; init; } = "02:00";
    public int ReprocessDays { get; init; } = 3;
    public int InitialBackfillDays { get; init; } = 90;
    public int BatchSize { get; init; } = 5000;
}

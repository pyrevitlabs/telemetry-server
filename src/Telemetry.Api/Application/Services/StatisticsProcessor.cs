using Microsoft.Extensions.Options;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Options;

namespace Telemetry.Api.Application.Services;

/// <summary>Coordinates aggregation, persistence and job state updates.</summary>
public sealed class StatisticsProcessor(
    ITelemetryStatisticsSource source,
    IStatisticsRepository repository,
    IStatisticsJobStateRepository stateRepository,
    StatisticsAggregator aggregator,
    IOptions<StatisticsOptions> options,
    ILogger<StatisticsProcessor> logger)
{
    private const string AlgorithmVersion = "1";

    /// <summary>Processes command and event aggregates for one UTC day.</summary>
    public async Task ProcessDayAsync(DateTime dateUtc, CancellationToken cancellationToken)
    {
        DateTime day = DateTime.SpecifyKind(dateUtc.Date, DateTimeKind.Utc);
        await ProcessCommandsAsync(day, cancellationToken);
        await ProcessEventsAsync(day, cancellationToken);
    }

    private async Task ProcessCommandsAsync(DateTime day, CancellationToken cancellationToken)
    {
        const string type = "command";
        if (!await stateRepository.TryStartAsync(type, day, AlgorithmVersion, cancellationToken)) return;
        try
        {
            var items = await aggregator.AggregateCommandsAsync(day, options.Value.BatchSize, source, cancellationToken);
            await repository.ReplaceCommandUsageAsync(day, items, cancellationToken);
            await stateRepository.MarkCompletedAsync(type, day, DateTime.UtcNow, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Statistics command aggregation failed for {DateUtc}", day);
            await stateRepository.MarkFailedAsync(type, day, ex.Message, cancellationToken);
        }
    }

    private async Task ProcessEventsAsync(DateTime day, CancellationToken cancellationToken)
    {
        const string type = "event";
        if (!await stateRepository.TryStartAsync(type, day, AlgorithmVersion, cancellationToken)) return;
        try
        {
            var items = await aggregator.AggregateEventsAsync(day, options.Value.BatchSize, source, cancellationToken);
            await repository.ReplaceEventUsageAsync(day, items, cancellationToken);
            await stateRepository.MarkCompletedAsync(type, day, DateTime.UtcNow, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Statistics event aggregation failed for {DateUtc}", day);
            await stateRepository.MarkFailedAsync(type, day, ex.Message, cancellationToken);
        }
    }
}

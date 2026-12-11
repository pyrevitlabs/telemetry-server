using Microsoft.Extensions.Options;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Options;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Services;

/// <summary>Coordinates aggregation, persistence and job state updates.</summary>
public sealed class StatisticsProcessor
{
    private readonly ITelemetryStatisticsSource _source;
    private readonly IStatisticsRepository _repository;
    private readonly IStatisticsJobStateRepository _stateRepository;
    private readonly StatisticsAggregator _aggregator;
    private readonly IOptions<StatisticsOptions> _options;
    private readonly ILogger<StatisticsProcessor> _logger;

    /// <summary>Coordinates aggregation, persistence and job state updates.</summary>
    public StatisticsProcessor(ITelemetryStatisticsSource source,
        IStatisticsRepository repository,
        IStatisticsJobStateRepository stateRepository,
        StatisticsAggregator aggregator,
        IOptions<StatisticsOptions> options,
        ILogger<StatisticsProcessor> logger)
    {
        _source = source;
        _repository = repository;
        _stateRepository = stateRepository;
        _aggregator = aggregator;
        _options = options;
        _logger = logger;
    }

    private const string AlgorithmVersion = "1";

    /// <summary>Processes command and event aggregates for one UTC day.</summary>
    public async Task ProcessDayAsync(DateTime dateUtc, CancellationToken cancellationToken,
        bool reprocessCompleted = true)
    {
        DateTime day = DateTime.SpecifyKind(dateUtc.Date, DateTimeKind.Utc);
        await ProcessCommandsAsync(day, reprocessCompleted, cancellationToken);
        await ProcessEventsAsync(day, reprocessCompleted, cancellationToken);
    }

    private async Task<bool> IsCompletedAsync(string type, DateTime day, CancellationToken cancellationToken)
    {
        StatisticsJobState? state = await _stateRepository.GetAsync(type, day, cancellationToken);
        return state is {Status: "completed", AlgorithmVersion: AlgorithmVersion};
    }

    private async Task ProcessCommandsAsync(DateTime day, bool reprocessCompleted,
        CancellationToken cancellationToken)
    {
        const string type = "command";
        if (!reprocessCompleted && await IsCompletedAsync(type, day, cancellationToken))
        {
            return;
        }

        if (!await _stateRepository.TryStartAsync(type, day, AlgorithmVersion, cancellationToken))
        {
            return;
        }

        try
        {
            IReadOnlyCollection<CommandUsageDaily> items =
                await _aggregator.AggregateCommandsAsync(day, _options.Value.BatchSize, _source, cancellationToken);
            
            await _repository.ReplaceCommandUsageAsync(day, items, cancellationToken);
            await _stateRepository.MarkCompletedAsync(type, day, DateTime.UtcNow, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Statistics command aggregation failed for {DateUtc}", day);
            await _stateRepository.MarkFailedAsync(type, day, ex.Message, cancellationToken);
        }
    }

    private async Task ProcessEventsAsync(DateTime day, bool reprocessCompleted,
        CancellationToken cancellationToken)
    {
        const string type = "event";
        if (!reprocessCompleted && await IsCompletedAsync(type, day, cancellationToken))
        {
            return;
        }

        if (!await _stateRepository.TryStartAsync(type, day, AlgorithmVersion, cancellationToken))
        {
            return;
        }

        try
        {
            IReadOnlyCollection<EventUsageDaily> items =
                await _aggregator.AggregateEventsAsync(day, _options.Value.BatchSize, _source, cancellationToken);
            await _repository.ReplaceEventUsageAsync(day, items, cancellationToken);
            await _stateRepository.MarkCompletedAsync(type, day, DateTime.UtcNow, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Statistics event aggregation failed for {DateUtc}", day);
            await _stateRepository.MarkFailedAsync(type, day, ex.Message, cancellationToken);
        }
    }
}
using Microsoft.Extensions.Options;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Options;
using Telemetry.Api.Application.Services;

namespace Telemetry.Api.Infrastructure;

internal sealed class StatisticsBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<StatisticsOptions> _options;
    private readonly ILogger<StatisticsBackgroundService> _logger;

    public StatisticsBackgroundService(IServiceScopeFactory scopeFactory,
        IOptions<StatisticsOptions> options,
        ILogger<StatisticsBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Value.Enabled)
        {
            _logger.LogInformation("Statistics background processing is disabled");
            return;
        }

        try
        {
            await using (AsyncServiceScope scope = _scopeFactory.CreateAsyncScope())
            {
                await scope.ServiceProvider.GetRequiredService<ITelemetryStatisticsSource>()
                    .EnsureTimestampIndexesAsync(stoppingToken);
            }

            DateTime today = DateTime.UtcNow.Date;
            await RecoverInterruptedDaysAsync(today, stoppingToken);

            for (int offset = _options.Value.ReprocessDays; offset >= 1; offset--)
            {
                await ProcessAsync(today.AddDays(-offset), stoppingToken);
            }

            await BackfillHistoryAsync(today, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                DateTime nextRun = NextRunUtc(DateTime.UtcNow, _options.Value.ScheduleUtc);
                await Task.Delay(nextRun - DateTime.UtcNow, stoppingToken);
                DateTime completedDay = DateTime.UtcNow.Date.AddDays(-1);
                for (int offset = _options.Value.ReprocessDays - 1; offset >= 0; offset--)
                {
                    await ProcessAsync(completedDay.AddDays(-offset), stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Statistics background processing stopped unexpectedly");
        }
    }

    private async Task RecoverInterruptedDaysAsync(DateTime today, CancellationToken cancellationToken)
    {
        IReadOnlyCollection<DateTime> interruptedDays;
        // There is one worker. Any running job found at startup belongs to a previous run.
        await using (AsyncServiceScope scope = _scopeFactory.CreateAsyncScope())
        {
            interruptedDays = await scope.ServiceProvider.GetRequiredService<IStatisticsJobStateRepository>()
                .RecoverInterruptedDaysAsync(cancellationToken);
        }

        DateTime recentStart = today.AddDays(-Math.Max(0, _options.Value.ReprocessDays));
        foreach (DateTime day in interruptedDays)
        {
            if (day < recentStart || day >= today)
            {
                await ProcessAsync(day, cancellationToken, reprocessCompleted: false);
            }
        }
    }

    private async Task BackfillHistoryAsync(DateTime today, CancellationToken cancellationToken)
    {
        DateTime? oldest;
        try
        {
            await using AsyncServiceScope scope = _scopeFactory.CreateAsyncScope();
            oldest = await scope.ServiceProvider.GetRequiredService<ITelemetryStatisticsSource>()
                .GetOldestTimestampUtcAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Could not determine the start of telemetry history");
            return;
        }

        if (oldest is not { } start)
        {
            return;
        }

        DateTime recentStart = today.AddDays(-Math.Max(0, _options.Value.ReprocessDays));
        for (DateTime day = start.Date; day < recentStart; day = day.AddDays(1))
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ProcessAsync(day, cancellationToken, reprocessCompleted: false);
        }
    }

    private async Task ProcessAsync(DateTime day, CancellationToken cancellationToken,
        bool reprocessCompleted = true)
    {
        try
        {
            await using AsyncServiceScope scope = _scopeFactory.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<StatisticsProcessor>()
                .ProcessDayAsync(day, cancellationToken, reprocessCompleted);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Statistics processing failed for {DateUtc}", day);
        }
    }

    private static DateTime NextRunUtc(DateTime nowUtc, string schedule)
    {
        if (!TimeOnly.TryParse(schedule, out TimeOnly time))
        {
            time = new TimeOnly(2, 0);
        }

        DateTime result = nowUtc.Date.Add(time.ToTimeSpan());
        return result <= nowUtc ? result.AddDays(1) : result;
    }
}

using Microsoft.Extensions.Options;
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
            DateTime today = DateTime.UtcNow.Date;
            int days = Math.Max(_options.Value.InitialBackfillDays, _options.Value.ReprocessDays);
            for (int offset = days; offset >= 1; offset--)
            {
                await ProcessAsync(today.AddDays(-offset), stoppingToken);
            }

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

    private async Task ProcessAsync(DateTime day, CancellationToken cancellationToken)
    {
        try
        {
            await using AsyncServiceScope scope = _scopeFactory.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<StatisticsProcessor>()
                .ProcessDayAsync(day, cancellationToken);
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
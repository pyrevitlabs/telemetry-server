using Microsoft.Extensions.Options;
using Telemetry.Api.Application.Options;
using Telemetry.Api.Application.Services;

namespace Telemetry.Api.Infrastructure;

internal sealed class StatisticsBackgroundService(
    IServiceScopeFactory scopeFactory,
    IOptions<StatisticsOptions> options,
    ILogger<StatisticsBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
        {
            logger.LogInformation("Statistics background processing is disabled");
            return;
        }

        try
        {
            DateTime today = DateTime.UtcNow.Date;
            int days = Math.Max(options.Value.InitialBackfillDays, options.Value.ReprocessDays);
            for (int offset = days; offset >= 1; offset--)
            {
                await ProcessAsync(today.AddDays(-offset), stoppingToken);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                DateTime nextRun = NextRunUtc(DateTime.UtcNow, options.Value.ScheduleUtc);
                await Task.Delay(nextRun - DateTime.UtcNow, stoppingToken);
                DateTime completedDay = DateTime.UtcNow.Date.AddDays(-1);
                for (int offset = options.Value.ReprocessDays - 1; offset >= 0; offset--)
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
            logger.LogCritical(ex, "Statistics background processing stopped unexpectedly");
        }
    }

    private async Task ProcessAsync(DateTime day, CancellationToken cancellationToken)
    {
        try
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<StatisticsProcessor>()
                .ProcessDayAsync(day, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Statistics processing failed for {DateUtc}", day);
        }
    }

    private static DateTime NextRunUtc(DateTime nowUtc, string schedule)
    {
        if (!TimeOnly.TryParse(schedule, out TimeOnly time)) time = new TimeOnly(2, 0);
        DateTime result = nowUtc.Date.Add(time.ToTimeSpan());
        return result <= nowUtc ? result.AddDays(1) : result;
    }
}

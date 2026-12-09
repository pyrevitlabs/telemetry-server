using Microsoft.AspNetCore.Mvc.Testing;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Services;

namespace Telemetry.Api.IntegrationTests;

[InheritsTests]
public class SqliteIntegrationTests : BaseIntegrationTest
{
    private readonly string _dbPath = $"telemetry_{Guid.NewGuid()}.db";

    protected override string DbProvider => "sqlite";
    protected override string ConnectionString => $"Data Source={_dbPath}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?> {["Statistics:Enabled"] = "false"}));
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }

    [Test]
    public async Task GetStatus_ReturnsOk()
    {
        // Act
        HttpResponseMessage response = await Client.GetAsync("/api/v2/status");

        // Assert
        response.EnsureSuccessStatusCode();
        string content = await response.Content.ReadAsStringAsync();
        await Assert.That(content).Contains("\"status\":\"pass\"");
        await Assert.That(content).Contains("Microsoft.EntityFrameworkCore.Sqlite");
    }

    [Test]
    public async Task PostedTelemetry_IsAvailableThroughStatisticsApiAfterRecalculation()
    {
        DateTime day = new(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc);
        DateTimeOffset start = new(day);
        DateTimeOffset firstExecution = start.ToOffset(TimeSpan.FromHours(-4));
        DateTimeOffset nextDay = start.AddDays(1);
        DateTimeOffset lastExecution = nextDay.AddTicks(-1).ToOffset(TimeSpan.FromHours(5.5));

        (await Client.PostAsJsonAsync("/api/v2/scripts", CreateSampleScriptDto(firstExecution)))
            .EnsureSuccessStatusCode();
        (await Client.PostAsJsonAsync("/api/v2/scripts", CreateSampleScriptDto(lastExecution, resultCode: 2)))
            .EnsureSuccessStatusCode();
        (await Client.PostAsJsonAsync("/api/v2/scripts", CreateSampleScriptDto(nextDay)))
            .EnsureSuccessStatusCode();
        (await Client.PostAsJsonAsync("/api/v2/events", CreateSampleEventDto(lastExecution, cancelled: true)))
            .EnsureSuccessStatusCode();
        (await Client.PostAsJsonAsync("/api/v2/events", CreateSampleEventDto(nextDay)))
            .EnsureSuccessStatusCode();

        await using (AsyncServiceScope scope = Services.CreateAsyncScope())
        {
            ITelemetryStatisticsSource source = scope.ServiceProvider.GetRequiredService<ITelemetryStatisticsSource>();
            DateTime? oldest = await source.GetOldestTimestampUtcAsync(CancellationToken.None);
            await Assert.That(oldest).IsEqualTo(day);
            await scope.ServiceProvider.GetRequiredService<StatisticsProcessor>()
                .ProcessDayAsync(day, CancellationToken.None);
        }

        string filter = $"fromUtc={day:yyyy-MM-dd}&toUtc={day:yyyy-MM-dd}";
        StatisticsOverviewDto? overview =
            await Client.GetFromJsonAsync<StatisticsOverviewDto>($"/api/v2/statistics/overview?{filter}");
        await Assert.That(overview!.TotalCommandExecutions).IsEqualTo(2L);
        await Assert.That(overview.SuccessCount).IsEqualTo(1L);
        await Assert.That(overview.ErrorCount).IsEqualTo(1L);
        await Assert.That(overview.ActiveUsers).IsEqualTo(1L);
        await Assert.That(overview.TotalEvents).IsEqualTo(1L);

        EventStatisticsDto[]? events =
            await Client.GetFromJsonAsync<EventStatisticsDto[]>($"/api/v2/statistics/events?{filter}");
        EventStatisticsDto revitEvent = events!.Single();
        await Assert.That(revitEvent.EventType).IsEqualTo("app-startup");
        await Assert.That(revitEvent.CancelCount).IsEqualTo(1L);
        await Assert.That(revitEvent.LastActivityUtc).IsEqualTo(lastExecution.UtcDateTime);
    }

    [Test]
    public async Task Restart_RetriesRunningJobsOutsideTheRecentWindowAndBeforeTelemetryHistory()
    {
        DateTime day = DateTime.UtcNow.Date.AddDays(-10);
        DateTime dayBeforeHistory = day.AddDays(-1);
        using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(15));
        CancellationToken cancellationToken = timeout.Token;

        (await Client.PostAsJsonAsync("/api/v2/scripts", CreateSampleScriptDto(new DateTimeOffset(day)),
            cancellationToken)).EnsureSuccessStatusCode();

        await using (AsyncServiceScope scope = Services.CreateAsyncScope())
        {
            IStatisticsJobStateRepository jobs = scope.ServiceProvider
                .GetRequiredService<IStatisticsJobStateRepository>();
            await Assert.That(await jobs.TryStartAsync("command", day, "1", cancellationToken)).IsTrue();
            await Assert.That(await jobs.TryStartAsync("event", dayBeforeHistory, "1", cancellationToken)).IsTrue();
        }

        // Stop the original host with the two claims still recorded as running.
        await base.DisposeAsync();

        await using WebApplicationFactory<Program> factory = new();
        await using WebApplicationFactory<Program> restarted = factory.WithWebHostBuilder(builder =>
        {
            ConfigureWebHost(builder);
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?> {["Statistics:Enabled"] = "true"}));
        });
        using HttpClient client = restarted.CreateClient();

        await using AsyncServiceScope restartedScope = restarted.Services.CreateAsyncScope();
        IStatisticsJobStateRepository restartedJobs = restartedScope.ServiceProvider
            .GetRequiredService<IStatisticsJobStateRepository>();
        while ((await restartedJobs.GetAsync("command", day, cancellationToken))?.Status != "completed"
               || (await restartedJobs.GetAsync("event", dayBeforeHistory, cancellationToken))?.Status != "completed")
        {
            await Task.Delay(TimeSpan.FromMilliseconds(50), cancellationToken);
        }

        string filter = FormattableString.Invariant($"fromUtc={day:yyyy-MM-dd}&toUtc={day:yyyy-MM-dd}");
        StatisticsOverviewDto? overview = await client.GetFromJsonAsync<StatisticsOverviewDto>(
            $"/api/v2/statistics/overview?{filter}", cancellationToken);
        await Assert.That(overview!.TotalCommandExecutions).IsEqualTo(1L);
    }
}

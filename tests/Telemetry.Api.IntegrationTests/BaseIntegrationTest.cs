using Microsoft.AspNetCore.Mvc.Testing;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Services;
using Telemetry.Api.Domain.Constants;
using TUnit.Core.Interfaces;

namespace Telemetry.Api.IntegrationTests;

public abstract class BaseIntegrationTest : WebApplicationFactory<Program>, IAsyncInitializer, IAsyncDisposable
{
    protected HttpClient Client { get; private set; } = null!;

    protected abstract string DbProvider { get; }
    protected abstract string ConnectionString { get; }
    protected virtual string? MongoDbDatabaseName => null;

    public new virtual async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
    }

    public virtual async Task InitializeAsync()
    {
        Client = CreateClient();
        await Task.CompletedTask;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("DbProvider", DbProvider);
        builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);

        if (MongoDbDatabaseName != null)
        {
            builder.UseSetting("MongoDbDatabaseName", MongoDbDatabaseName);
        }

        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?> {["Statistics:Enabled"] = "false"}));
    }

    protected ScriptRecordDto CreateSampleScriptDto()
    {
        return CreateSampleScriptDto(DateTimeOffset.UtcNow);
    }

    protected ScriptRecordDto CreateSampleScriptDto(DateTimeOffset timestamp, int resultCode = 0)
    {
        return new ScriptRecordDto
        {
            SessionId = Guid.NewGuid(),
            Meta = new MetaDto {SchemaVersion = new Version(2, 0)},
            Timestamp = timestamp,
            Username = "testuser",
            HostUsername = "hostuser",
            RevitBuild = "2024.1",
            RevitVersion = "2024",
            PyRevitVersion = "4.8.14",
            CloneName = "master",
            IsDebug = false,
            IsConfig = false,
            IsExecFromGui = true,
            ExecId = Guid.NewGuid().ToString(),
            ExecTimestamp = timestamp,
            CommandBundle = "test.extension",
            CommandExtension = "test",
            CommandName = "Test Command",
            CommandUniqueName = "test.command.unique",
            DocumentName = "test.rvt",
            DocumentPath = @"C:\test.rvt",
            ResultCode = resultCode,
            ScriptPath = @"C:\scripts\test.py",
            Trace = new TraceInfoDto
            {
                Message = "test trace message",
                Engine = new EngineInfoDto
                {
                    Type = "ironpython", Version = "2.7.12", SysPath = ["path1", "path2"], Configs = "{}"
                }
            },
            CommandResults = "{}"
        };
    }

    protected EventRecordDto CreateSampleEventDto()
    {
        return CreateSampleEventDto(DateTimeOffset.UtcNow);
    }

    protected EventRecordDto CreateSampleEventDto(DateTimeOffset timestamp, bool cancelled = false)
    {
        return new EventRecordDto
        {
            HandlerId = Guid.NewGuid(),
            Meta = new MetaDto {SchemaVersion = new Version(2, 0)},
            EventType = "app-startup",
            Status = "success",
            Timestamp = timestamp,
            Username = "testuser",
            HostUsername = "hostuser",
            RevitBuild = "2024.1",
            RevitVersion = "2024",
            Cancelled = cancelled,
            DocumentId = 12345,
            DocumentType = "Project",
            DocumentTemplate = "template.rte",
            DocumentName = "test.rvt",
            DocumentPath = "C:\\test.rvt",
            ProjectName = "Test Project",
            ProjectNum = "123-456",
            EventArgs = "{}"
        };
    }

    [Test]
    public async Task PostScript_ReturnsOk()
    {
        // Arrange
        ScriptRecordDto dto = CreateSampleScriptDto();

        // Act
        HttpResponseMessage response = await Client.PostAsJsonAsync("/api/v2/scripts", dto);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Test]
    public async Task PostEvent_ReturnsOk()
    {
        // Arrange
        EventRecordDto dto = CreateSampleEventDto();

        // Act
        HttpResponseMessage response = await Client.PostAsJsonAsync("/api/v2/events", dto);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Test]
    public async Task PostRawScript_ReturnsOk()
    {
        // Arrange
        string content = await File.ReadAllTextAsync("assets/script.json");
        StringContent stringContent = new(content, Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await Client.PostAsync("/api/v2/scripts", stringContent);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Test]
    public async Task PostRawEvent_ReturnsOk()
    {
        // Arrange
        string content = await File.ReadAllTextAsync("assets/event.json");
        StringContent stringContent = new(content, Encoding.UTF8, "application/json");

        // Act
        HttpResponseMessage response = await Client.PostAsync("/api/v2/events", stringContent);

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Test]
    public async Task PostedTelemetry_IsAvailableThroughStatisticsApiAfterRecalculation()
    {
        DateTime day = new(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc);
        DateTimeOffset start = new(day);
        DateTimeOffset firstExecution = start;
        DateTimeOffset nextDay = start.AddDays(1);
        DateTimeOffset lastExecution = nextDay.AddMilliseconds(-1);
        if (DbProvider == "sqlite")
        {
            // Exercise SQLite's UTC conversion with the full precision of DateTimeOffset.
            firstExecution = start.ToOffset(TimeSpan.FromHours(-4));
            lastExecution = nextDay.AddTicks(-1).ToOffset(TimeSpan.FromHours(5.5));
        }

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

        string eventFilter = $"{filter}&eventType=app-startup&username=TeStUsEr";
        EventStatisticsDto[]? events =
            await Client.GetFromJsonAsync<EventStatisticsDto[]>($"/api/v2/statistics/events?{eventFilter}");
        EventStatisticsDto revitEvent = events!.Single();
        await Assert.That(revitEvent.EventType).IsEqualTo("app-startup");
        await Assert.That(revitEvent.CancelCount).IsEqualTo(1L);
        await Assert.That(revitEvent.LastActivityUtc).IsEqualTo(lastExecution.UtcDateTime);

        RevitVersionStatisticsDto[]? versions = await Client.GetFromJsonAsync<RevitVersionStatisticsDto[]>(
            $"/api/v2/statistics/events/revit-versions?{eventFilter}");
        RevitVersionStatisticsDto version = versions!.Single();
        await Assert.That(version.RevitVersion).IsEqualTo("2024");
        await Assert.That(version.Count).IsEqualTo(1L);

        StatisticsOverviewDto? filteredOverview = await Client.GetFromJsonAsync<StatisticsOverviewDto>(
            $"/api/v2/statistics/overview?{filter}&eventType=missing&username=TeStUsEr");
        await Assert.That(filteredOverview!.TotalEvents).IsEqualTo(0L);
        await Assert.That(filteredOverview.TotalCommandExecutions).IsEqualTo(2L);

        UserDetailDto? user = await Client.GetFromJsonAsync<UserDetailDto>(
            $"/api/v2/statistics/users/TeStUsEr?{filter}");
        await Assert.That(user!.Username).IsEqualTo("testuser");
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

        if (MongoDbDatabaseName is not null)
        {
            IMongoDatabase mongoDatabase = restartedScope.ServiceProvider.GetRequiredService<IMongoDatabase>();
            foreach ((string collection, string field) in new[]
                     {
                         ("scripts", PropertyNames.ExecTimestamp), ("events", PropertyNames.Timestamp)
                     })
            {
                using IAsyncCursor<BsonDocument> cursor = await mongoDatabase.GetCollection<BsonDocument>(collection)
                    .Indexes.ListAsync(cancellationToken);
                List<BsonDocument> indexes = await cursor.ToListAsync(cancellationToken);
                await Assert.That(indexes.Any(index => index["key"].Equals(new BsonDocument(field, 1)))).IsTrue();
            }
        }

        string filter = FormattableString.Invariant($"fromUtc={day:yyyy-MM-dd}&toUtc={day:yyyy-MM-dd}");
        StatisticsOverviewDto? overview = await client.GetFromJsonAsync<StatisticsOverviewDto>(
            $"/api/v2/statistics/overview?{filter}", cancellationToken);
        await Assert.That(overview!.TotalCommandExecutions).IsEqualTo(1L);
    }
}

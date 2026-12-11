using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Application.Services;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.UnitTests.Application.Services;

public class StatisticsAggregatorTests
{
    [Test]
    public async Task AggregateCommands_GroupsByBusinessKeyAndCountsUnknownSeparately()
    {
        DateTime day = new(2026, 2, 3, 0, 0, 0, DateTimeKind.Utc);
        FakeSource source = new()
        {
            Scripts =
            [
                Script(day.AddHours(1), " user ", " ext ", " command ", "Name", "2026", 0),
                Script(day.AddHours(2), "USER", "ext", "command", "Renamed", "2026", 1),
                Script(day.AddHours(3), "user", "ext", "command", "Name", "2026", 2),
                Script(day.AddHours(4), "user", "ext", "command", "Name", "2026", 10),
                Script(day.AddHours(5), "user", "ext", "command", "Name", "2026", 99),
                Script(day.AddDays(1), "user", "ext", "command", "Name", "2026", 0)
            ]
        };

        IReadOnlyCollection<CommandUsageDaily> result = await new StatisticsAggregator()
            .AggregateCommandsAsync(day, 10, source, CancellationToken.None);
        CommandUsageDaily item = result.Single();

        await Assert.That(item.Username).IsEqualTo("user");
        await Assert.That(item.ExecutionCount).IsEqualTo(5);
        await Assert.That(item.SuccessCount).IsEqualTo(1);
        await Assert.That(item.ErrorCount).IsEqualTo(2);
        await Assert.That(item.SystemExitCount).IsEqualTo(1);
        await Assert.That(item.UnknownCount).IsEqualTo(1);
        await Assert.That(item.CommandName).IsEqualTo("Name");
        await Assert.That(item.LastExecutionUtc).IsEqualTo(day.AddHours(5));
    }

    [Test]
    public async Task AggregateEvents_UsesUtcHalfOpenIntervalAndCountsCancellation()
    {
        DateTime day = new(2026, 2, 3, 0, 0, 0, DateTimeKind.Utc);
        FakeSource source = new()
        {
            Events =
            [
                Event(day.AddTicks(1), "user", "opened", "2026", false),
                Event(day.AddHours(1), "User", "opened", "2026", true),
                Event(day.AddDays(1), "user", "opened", "2026", true)
            ]
        };

        IReadOnlyCollection<EventUsageDaily> result = await new StatisticsAggregator()
            .AggregateEventsAsync(day, 10, source, CancellationToken.None);
        EventUsageDaily item = result.Single();

        await Assert.That(item.Username).IsEqualTo("user");
        await Assert.That(item.EventCount).IsEqualTo(2);
        await Assert.That(item.CancelCount).IsEqualTo(1);
        await Assert.That(item.LastEventUtc).IsEqualTo(day.AddHours(1));
    }

    private static ScriptRecord Script(DateTime timestamp, string username, string extension,
        string commandId, string commandName, string revitVersion, int resultCode)
    {
        return new ScriptRecord
        {
            Id = Guid.NewGuid(),
            Timestamp = timestamp,
            ExecTimestamp = timestamp,
            Username = username,
            RevitBuild = "build",
            RevitVersion = revitVersion,
            PyRevitVersion = "pyrevit",
            CloneName = "clone",
            ExecId = Guid.NewGuid().ToString(),
            CommandBundle = "bundle",
            CommandExtension = extension,
            CommandName = commandName,
            CommandUniqueName = commandId,
            ResultCode = resultCode,
            ScriptPath = "script.py",
            Trace = new TraceInfo {Message = "message", Engine = new EngineInfo {Type = "engine", Version = "1"}}
        };
    }

    private static EventRecord Event(DateTime timestamp, string username, string type, string version,
        bool cancelled)
    {
        return new EventRecord
        {
            Id = Guid.NewGuid(),
            HandlerId = Guid.NewGuid(),
            EventType = type,
            Timestamp = timestamp,
            Username = username,
            RevitBuild = "build",
            RevitVersion = version,
            Cancelled = cancelled
        };
    }

    private sealed class FakeSource : ITelemetryStatisticsSource
    {
        public Task EnsureTimestampIndexesAsync(CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<DateTime?> GetOldestTimestampUtcAsync(CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public IReadOnlyCollection<ScriptRecord> Scripts { get; init; } = [];
        public IReadOnlyCollection<EventRecord> Events { get; init; } = [];

        public async IAsyncEnumerable<ScriptRecord> ReadScriptsAsync(DateTime fromUtc, DateTime toUtc,
            int batchSize,
            [System.Runtime.CompilerServices.EnumeratorCancellation]
            CancellationToken cancellationToken)
        {
            foreach (ScriptRecord item in Scripts)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return item;
                await Task.Yield();
            }
        }

        public async IAsyncEnumerable<EventRecord> ReadEventsAsync(DateTime fromUtc, DateTime toUtc,
            int batchSize,
            [System.Runtime.CompilerServices.EnumeratorCancellation]
            CancellationToken cancellationToken)
        {
            foreach (EventRecord item in Events)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return item;
                await Task.Yield();
            }
        }
    }
}

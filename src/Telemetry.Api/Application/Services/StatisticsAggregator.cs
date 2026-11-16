using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Services;

/// <summary>Aggregates source telemetry into daily statistics.</summary>
public sealed class StatisticsAggregator
{
    /// <summary>Aggregates command executions for a UTC day.</summary>
    public async Task<IReadOnlyCollection<CommandUsageDaily>> AggregateCommandsAsync(
        DateTime dateUtc,
        int batchSize,
        ITelemetryStatisticsSource source,
        CancellationToken cancellationToken)
    {
        DateTime day = StartOfUtcDay(dateUtc);
        DateTime nextDay = day.AddDays(1);
        Dictionary<CommandKey, CommandAccumulator> groups = new();

        await foreach (ScriptRecord record in source.ReadScriptsAsync(day, nextDay, batchSize, cancellationToken).WithCancellation(cancellationToken))
        {
            DateTime executionUtc = record.ExecTimestamp.UtcDateTime;
            if (executionUtc < day || executionUtc >= nextDay)
            {
                continue;
            }

            CommandKey key = new(
                Normalize(record.Username),
                Normalize(record.CommandExtension),
                Normalize(record.CommandUniqueName),
                Normalize(record.RevitVersion));

            if (!groups.TryGetValue(key, out CommandAccumulator? accumulator))
            {
                accumulator = new CommandAccumulator(key, Normalize(record.CommandName));
                groups.Add(key, accumulator);
            }

            accumulator.Add(record.ResultCode, executionUtc);
        }

        return groups.Values.Select(item => item.ToModel(day)).ToArray();
    }

    /// <summary>Aggregates Revit events for a UTC day.</summary>
    public async Task<IReadOnlyCollection<EventUsageDaily>> AggregateEventsAsync(
        DateTime dateUtc,
        int batchSize,
        ITelemetryStatisticsSource source,
        CancellationToken cancellationToken)
    {
        DateTime day = StartOfUtcDay(dateUtc);
        DateTime nextDay = day.AddDays(1);
        Dictionary<EventKey, EventAccumulator> groups = new();

        await foreach (EventRecord record in source.ReadEventsAsync(day, nextDay, batchSize, cancellationToken).WithCancellation(cancellationToken))
        {
            DateTime eventUtc = record.Timestamp.UtcDateTime;
            if (eventUtc < day || eventUtc >= nextDay)
            {
                continue;
            }

            EventKey key = new(
                Normalize(record.Username),
                Normalize(record.EventType),
                Normalize(record.RevitVersion));

            if (!groups.TryGetValue(key, out EventAccumulator? accumulator))
            {
                accumulator = new EventAccumulator(key);
                groups.Add(key, accumulator);
            }

            accumulator.Add(record.Cancelled == true, eventUtc);
        }

        return groups.Values.Select(item => item.ToModel(day)).ToArray();
    }

    private static DateTime StartOfUtcDay(DateTime dateUtc) =>
        DateTime.SpecifyKind(dateUtc.Date, DateTimeKind.Utc);

    private static string Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "unknown" : value.Trim();

    private readonly record struct CommandKey(
        string Username,
        string ExtensionId,
        string CommandId,
        string RevitVersion);

    private sealed class CommandAccumulator(CommandKey key, string commandName)
    {
        private long _success;
        private long _error;
        private long _cancel;
        private long _unknown;
        private DateTime _lastExecutionUtc;

        public void Add(int resultCode, DateTime executionUtc)
        {
            switch (CommandResultClassifier.Classify(resultCode))
            {
                case CommandResult.Success:
                    _success++;
                    break;
                case CommandResult.Error:
                    _error++;
                    break;
                case CommandResult.Cancel:
                    _cancel++;
                    break;
                default:
                    _unknown++;
                    break;
            }

            if (executionUtc > _lastExecutionUtc)
            {
                _lastExecutionUtc = executionUtc;
            }
        }

        public CommandUsageDaily ToModel(DateTime dateUtc) => new()
        {
            Id = CreateId(dateUtc, key.Username, key.ExtensionId, key.CommandId, key.RevitVersion),
            DateUtc = dateUtc,
            Username = key.Username,
            ExtensionId = key.ExtensionId,
            CommandId = key.CommandId,
            CommandName = commandName,
            RevitVersion = key.RevitVersion,
            ExecutionCount = _success + _error + _cancel + _unknown,
            SuccessCount = _success,
            ErrorCount = _error,
            CancelCount = _cancel,
            UnknownCount = _unknown,
            LastExecutionUtc = _lastExecutionUtc
        };
    }

    private readonly record struct EventKey(string Username, string EventType, string RevitVersion);

    private sealed class EventAccumulator(EventKey key)
    {
        private long _count;
        private long _cancel;
        private DateTime _lastEventUtc;

        public void Add(bool cancelled, DateTime eventUtc)
        {
            _count++;
            if (cancelled)
            {
                _cancel++;
            }

            if (eventUtc > _lastEventUtc)
            {
                _lastEventUtc = eventUtc;
            }
        }

        public EventUsageDaily ToModel(DateTime dateUtc) => new()
        {
            Id = CreateId(dateUtc, key.Username, key.EventType, key.RevitVersion),
            DateUtc = dateUtc,
            Username = key.Username,
            EventType = key.EventType,
            RevitVersion = key.RevitVersion,
            EventCount = _count,
            CancelCount = _cancel,
            LastEventUtc = _lastEventUtc
        };
    }

    private static Guid CreateId(DateTime dateUtc, params string[] keyParts)
    {
        string value = $"{dateUtc:O}|{string.Join('|', keyParts)}";
        byte[] bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value));
        return new Guid(bytes[..16]);
    }
}

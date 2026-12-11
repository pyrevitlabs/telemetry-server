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

        await foreach (ScriptRecord record in source.ReadScriptsAsync(day, nextDay, batchSize, cancellationToken)
                           .WithCancellation(cancellationToken))
        {
            DateTime executionUtc = record.ExecTimestamp.UtcDateTime;
            if (executionUtc < day || executionUtc >= nextDay)
            {
                continue;
            }

            CommandKey key = new(
                StatisticsUsername.Normalize(record.Username),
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

        await foreach (EventRecord record in source.ReadEventsAsync(day, nextDay, batchSize, cancellationToken)
                           .WithCancellation(cancellationToken))
        {
            DateTime eventUtc = record.Timestamp.UtcDateTime;
            if (eventUtc < day || eventUtc >= nextDay)
            {
                continue;
            }

            EventKey key = new(
                StatisticsUsername.Normalize(record.Username),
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

    private static DateTime StartOfUtcDay(DateTime dateUtc)
    {
        return DateTime.SpecifyKind(dateUtc.Date, DateTimeKind.Utc);
    }

    private static string Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? "unknown" : value.Trim();
    }

    private readonly record struct CommandKey
    {
        public CommandKey(string Username,
            string ExtensionId,
            string CommandId,
            string RevitVersion)
        {
            this.Username = Username;
            this.ExtensionId = ExtensionId;
            this.CommandId = CommandId;
            this.RevitVersion = RevitVersion;
        }

        public string Username { get; init; }
        public string ExtensionId { get; init; }
        public string CommandId { get; init; }
        public string RevitVersion { get; init; }

        public void Deconstruct(out string Username, out string ExtensionId, out string CommandId, out string RevitVersion)
        {
            Username = this.Username;
            ExtensionId = this.ExtensionId;
            CommandId = this.CommandId;
            RevitVersion = this.RevitVersion;
        }
    }

    private sealed class CommandAccumulator
    {
        private long _success;
        private long _error;
        private long _systemExit;
        private long _unknown;
        private DateTime _lastExecutionUtc;
        private readonly CommandKey _key;
        private readonly string _commandName;

        public CommandAccumulator(CommandKey key, string commandName)
        {
            _key = key;
            _commandName = commandName;
        }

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
                case CommandResult.SystemExit:
                    _systemExit++;
                    break;
                case CommandResult.Unknown:
                default:
                    _unknown++;
                    break;
            }

            if (executionUtc > _lastExecutionUtc)
            {
                _lastExecutionUtc = executionUtc;
            }
        }

        public CommandUsageDaily ToModel(DateTime dateUtc)
        {
            return new CommandUsageDaily
            {
                Id = CreateId(dateUtc, _key.Username, _key.ExtensionId, _key.CommandId, _key.RevitVersion),
                DateUtc = dateUtc,
                Username = _key.Username,
                ExtensionId = _key.ExtensionId,
                CommandId = _key.CommandId,
                CommandName = _commandName,
                RevitVersion = _key.RevitVersion,
                ExecutionCount = _success + _error + _systemExit + _unknown,
                SuccessCount = _success,
                ErrorCount = _error,
                SystemExitCount = _systemExit,
                UnknownCount = _unknown,
                LastExecutionUtc = _lastExecutionUtc
            };
        }
    }

    private readonly record struct EventKey
    {
        public EventKey(string Username, string EventType, string RevitVersion)
        {
            this.Username = Username;
            this.EventType = EventType;
            this.RevitVersion = RevitVersion;
        }

        public string Username { get; init; }
        public string EventType { get; init; }
        public string RevitVersion { get; init; }

        public void Deconstruct(out string Username, out string EventType, out string RevitVersion)
        {
            Username = this.Username;
            EventType = this.EventType;
            RevitVersion = this.RevitVersion;
        }
    }

    private sealed class EventAccumulator
    {
        private long _count;
        private long _cancel;
        private DateTime _lastEventUtc;
        private readonly EventKey _key;

        public EventAccumulator(EventKey key)
        {
            _key = key;
        }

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

        public EventUsageDaily ToModel(DateTime dateUtc)
        {
            return new EventUsageDaily
            {
                Id = CreateId(dateUtc, _key.Username, _key.EventType, _key.RevitVersion),
                DateUtc = dateUtc,
                Username = _key.Username,
                EventType = _key.EventType,
                RevitVersion = _key.RevitVersion,
                EventCount = _count,
                CancelCount = _cancel,
                LastEventUtc = _lastEventUtc
            };
        }
    }

    private static Guid CreateId(DateTime dateUtc, params string[] keyParts)
    {
        string value = $"{dateUtc:O}|{string.Join('|', keyParts)}";
        byte[] bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value));
        return new Guid(bytes[..16]);
    }
}

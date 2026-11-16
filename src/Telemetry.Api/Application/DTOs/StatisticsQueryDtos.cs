namespace Telemetry.Api.Application.DTOs;

public sealed class StatisticsQueryFilter
{
    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }
    public string? ExtensionId { get; init; }
    public string? CommandId { get; init; }
    public string? RevitVersion { get; init; }
}

public sealed class StatisticsValueDto
{
    public required string Key { get; init; }
    public long Count { get; init; }
    public long UniqueUsers { get; init; }
}

public sealed class StatisticsTrendDto
{
    public DateTime DateUtc { get; init; }
    public long Count { get; init; }
    public long UniqueUsers { get; init; }
}

public sealed class CommandResultStatisticsDto
{
    public long SuccessCount { get; init; }
    public long ErrorCount { get; init; }
    public long CancelCount { get; init; }
    public long UnknownCount { get; init; }
}

public sealed class EventStatisticsDto
{
    public required string EventType { get; init; }
    public long EventCount { get; init; }
    public long CancelCount { get; init; }
    public long UniqueUsers { get; init; }
}

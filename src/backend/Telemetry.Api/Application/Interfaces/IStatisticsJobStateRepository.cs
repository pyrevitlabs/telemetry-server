using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Interfaces;

/// <summary>Persists the state of statistics aggregation jobs.</summary>
public interface IStatisticsJobStateRepository
{
    /// <summary>Releases jobs left running by the previous worker and returns the days to retry.</summary>
    Task<IReadOnlyCollection<DateTime>> RecoverInterruptedDaysAsync(CancellationToken cancellationToken);

    /// <summary>Gets the state for a statistics type and UTC day.</summary>
    Task<StatisticsJobState?> GetAsync(
        string statisticsType,
        DateTime dateUtc,
        CancellationToken cancellationToken);

    /// <summary>Attempts to claim a period for processing.</summary>
    Task<bool> TryStartAsync(
        string statisticsType,
        DateTime dateUtc,
        string algorithmVersion,
        CancellationToken cancellationToken);

    /// <summary>Marks a period as successfully completed.</summary>
    Task MarkCompletedAsync(
        string statisticsType,
        DateTime dateUtc,
        DateTime completedUtc,
        CancellationToken cancellationToken);

    /// <summary>Marks a period as failed and records the error.</summary>
    Task MarkFailedAsync(
        string statisticsType,
        DateTime dateUtc,
        string error,
        CancellationToken cancellationToken);
}

using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Interfaces;

public interface IStatisticsJobStateRepository
{
    Task<StatisticsJobState?> GetAsync(
        string statisticsType,
        DateTime dateUtc,
        CancellationToken cancellationToken);

    Task<bool> TryStartAsync(
        string statisticsType,
        DateTime dateUtc,
        string algorithmVersion,
        CancellationToken cancellationToken);

    Task MarkCompletedAsync(
        string statisticsType,
        DateTime dateUtc,
        DateTime completedUtc,
        CancellationToken cancellationToken);

    Task MarkFailedAsync(
        string statisticsType,
        DateTime dateUtc,
        string error,
        CancellationToken cancellationToken);
}

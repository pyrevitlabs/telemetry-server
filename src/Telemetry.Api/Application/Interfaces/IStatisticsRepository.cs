using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Interfaces;

/// <summary>Stores replacement snapshots of daily statistics.</summary>
public interface IStatisticsRepository
{
    /// <summary>Replaces command statistics for one UTC day.</summary>
    Task ReplaceCommandUsageAsync(
        DateTime dateUtc,
        IReadOnlyCollection<CommandUsageDaily> items,
        CancellationToken cancellationToken);

    /// <summary>Replaces event statistics for one UTC day.</summary>
    Task ReplaceEventUsageAsync(
        DateTime dateUtc,
        IReadOnlyCollection<EventUsageDaily> items,
        CancellationToken cancellationToken);
}

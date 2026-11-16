using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Application.Interfaces;

public interface IStatisticsRepository
{
    Task ReplaceCommandUsageAsync(
        DateTime dateUtc,
        IReadOnlyCollection<CommandUsageDaily> items,
        CancellationToken cancellationToken);

    Task ReplaceEventUsageAsync(
        DateTime dateUtc,
        IReadOnlyCollection<EventUsageDaily> items,
        CancellationToken cancellationToken);
}

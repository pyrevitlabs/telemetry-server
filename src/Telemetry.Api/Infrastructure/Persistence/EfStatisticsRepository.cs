using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class EfStatisticsRepository(ApplicationDbContext context) : IStatisticsRepository
{
    public async Task ReplaceCommandUsageAsync(DateTime dateUtc,
        IReadOnlyCollection<CommandUsageDaily> items, CancellationToken cancellationToken)
    {
        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction =
            context.Database.IsRelational() ? await context.Database.BeginTransactionAsync(cancellationToken) : null;
        await context.CommandUsageDaily.Where(item => item.DateUtc == dateUtc)
            .ExecuteDeleteAsync(cancellationToken);
        await context.CommandUsageDaily.AddRangeAsync(items, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        if (transaction != null)
        {
            await transaction.CommitAsync(cancellationToken);
        }
    }

    public async Task ReplaceEventUsageAsync(DateTime dateUtc,
        IReadOnlyCollection<EventUsageDaily> items, CancellationToken cancellationToken)
    {
        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction =
            context.Database.IsRelational() ? await context.Database.BeginTransactionAsync(cancellationToken) : null;
        await context.EventUsageDaily.Where(item => item.DateUtc == dateUtc)
            .ExecuteDeleteAsync(cancellationToken);
        await context.EventUsageDaily.AddRangeAsync(items, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        if (transaction != null)
        {
            await transaction.CommitAsync(cancellationToken);
        }
    }
}

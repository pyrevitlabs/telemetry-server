using Microsoft.EntityFrameworkCore;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class EfStatisticsRepository : IStatisticsRepository
{
    private readonly ApplicationDbContext _context;

    public EfStatisticsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task ReplaceCommandUsageAsync(DateTime dateUtc,
        IReadOnlyCollection<CommandUsageDaily> items, CancellationToken cancellationToken)
    {
        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction =
            _context.Database.IsRelational()
                ? await _context.Database.BeginTransactionAsync(cancellationToken)
                : null;
        
        IQueryable<CommandUsageDaily> existing = _context.CommandUsageDaily.Where(item => item.DateUtc == dateUtc);
        if (transaction != null)
        {
            await existing.ExecuteDeleteAsync(cancellationToken);
        }
        else
        {
            _context.CommandUsageDaily.RemoveRange(await existing.ToListAsync(cancellationToken));
        }
        
        await _context.CommandUsageDaily.AddRangeAsync(items, cancellationToken);
        
        await _context.SaveChangesAsync(cancellationToken);
       
        if (transaction != null)
        {
            await transaction.CommitAsync(cancellationToken);
        }
    }

    public async Task ReplaceEventUsageAsync(DateTime dateUtc,
        IReadOnlyCollection<EventUsageDaily> items, CancellationToken cancellationToken)
    {
        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction =
            _context.Database.IsRelational()
                ? await _context.Database.BeginTransactionAsync(cancellationToken)
                : null;
        
        await _context.EventUsageDaily
            .Where(item => item.DateUtc == dateUtc)
            .ExecuteDeleteAsync(cancellationToken);
        
        await _context.EventUsageDaily.AddRangeAsync(items, cancellationToken);
        
        await _context.SaveChangesAsync(cancellationToken);
       
        if (transaction != null)
        {
            await transaction.CommitAsync(cancellationToken);
        }
    }
}
using MongoDB.Driver;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Domain.Models;

namespace Telemetry.Api.Infrastructure.Persistence;

internal sealed class MongoNativeStatisticsRepository : IStatisticsRepository
{
    private readonly IMongoCollection<EventUsageDaily> _events;
    private readonly IMongoCollection<CommandUsageDaily> _commands;

    public MongoNativeStatisticsRepository(IMongoDatabase database)
    {
        _events = database.GetCollection<EventUsageDaily>("event_usage_daily");
        _commands = database.GetCollection<CommandUsageDaily>("command_usage_daily");
    }

    public async Task ReplaceCommandUsageAsync(DateTime dateUtc, IReadOnlyCollection<CommandUsageDaily> items,
        CancellationToken cancellationToken)
    {
        await EnsureIndexesAsync(cancellationToken);
        await _commands.DeleteManyAsync(item => item.DateUtc == dateUtc, cancellationToken);
       
        if (items.Count > 0)
        {
            await _commands.InsertManyAsync(items, cancellationToken: cancellationToken);
        }
    }

    public async Task ReplaceEventUsageAsync(DateTime dateUtc, IReadOnlyCollection<EventUsageDaily> items,
        CancellationToken cancellationToken)
    {
        await EnsureIndexesAsync(cancellationToken);
        await _events.DeleteManyAsync(item => item.DateUtc == dateUtc, cancellationToken);
       
        if (items.Count > 0)
        {
            await _events.InsertManyAsync(items, cancellationToken: cancellationToken);
        }
    }

    private async Task EnsureIndexesAsync(CancellationToken cancellationToken)
    {
        await _commands.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<CommandUsageDaily>(Builders<CommandUsageDaily>.IndexKeys
                    .Ascending(item => item.DateUtc)
                    .Ascending(item => item.Username)
                    .Ascending(item => item.ExtensionId)
                    .Ascending(item => item.CommandId)
                    .Ascending(item => item.RevitVersion),
                new CreateIndexOptions {Unique = true}),
            
            new CreateIndexModel<CommandUsageDaily>(
                Builders<CommandUsageDaily>.IndexKeys
                    .Ascending(item => item.DateUtc))
        ], cancellationToken);
        await _events.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<EventUsageDaily>(Builders<EventUsageDaily>.IndexKeys
                .Ascending(item => item.DateUtc)
                .Ascending(item => item.Username)
                .Ascending(item => item.EventType)
                .Ascending(item => item.RevitVersion), new CreateIndexOptions {Unique = true}),
            
            new CreateIndexModel<EventUsageDaily>(
                Builders<EventUsageDaily>.IndexKeys
                    .Ascending(item => item.DateUtc))
        ], cancellationToken);
    }
}